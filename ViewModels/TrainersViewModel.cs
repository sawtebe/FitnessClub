using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows;
using System.Windows.Data;
using System.Windows.Input;
using FitnessClub.Data;
using FitnessClub.Models;
using FitnessClub.Mvvm;
using FitnessClub.Patterns;

namespace FitnessClub.ViewModels;

public class TrainersViewModel : PageViewModel, INavigationAware
{
    public ObservableCollection<Trainer> AllTrainers { get; } = new();
    public ICollectionView TrainersView { get; }
    public ObservableCollection<Workout> TrainerWorkouts { get; } = new();

    private Trainer? _selected;
    public Trainer? Selected
    {
        get => _selected;
        set
        {
            if (!Set(ref _selected, value)) return;
            if (value != null)
            {
                IsNewTrainer = false;
                IsEditing = true;
                EditName = value.FullName;
                EditSpecialization = value.Specialization;
                LoadWorkouts(value);
            }
            OnPropertyChanged(nameof(HasSelectedTrainer));
            OnPropertyChanged(nameof(EditorTitle));
            CommandManager.InvalidateRequerySuggested();
        }
    }

    private string _searchText = "";
    public string SearchText
    {
        get => _searchText;
        set
        {
            if (Set(ref _searchText, value)) RefreshFilter();
        }
    }

    private bool _isEditing;
    public bool IsEditing
    {
        get => _isEditing;
        set => Set(ref _isEditing, value);
    }

    private bool _isNewTrainer;
    public bool IsNewTrainer
    {
        get => _isNewTrainer;
        set
        {
            if (!Set(ref _isNewTrainer, value)) return;
            OnPropertyChanged(nameof(EditorTitle));
        }
    }

    private string _editName = "";
    public string EditName
    {
        get => _editName;
        set => Set(ref _editName, value);
    }

    private string _editSpecialization = "";
    public string EditSpecialization
    {
        get => _editSpecialization;
        set => Set(ref _editSpecialization, value);
    }

    public bool HasSelectedTrainer => Selected != null;
    public bool HasWorkouts => TrainerWorkouts.Count > 0;
    public bool IsListEmpty => TrainersView.IsEmpty;
    public string EditorTitle => IsNewTrainer ? "Новый тренер" : "Карточка тренера";

    public ICommand RefreshCommand { get; }
    public ICommand NewTrainerCommand { get; }
    public ICommand SaveTrainerCommand { get; }
    public ICommand CancelEditCommand { get; }
    public ICommand DeleteTrainerCommand { get; }

    public TrainersViewModel()
    {
        TrainersView = CollectionViewSource.GetDefaultView(AllTrainers);
        TrainersView.Filter = FilterTrainer;

        RefreshCommand = new RelayCommand(_ =>
        {
            Load();
            SetStatus("Список тренеров обновлён");
        });
        NewTrainerCommand = new RelayCommand(_ => StartNewTrainer());
        SaveTrainerCommand = new RelayCommand(_ => SaveTrainer());
        CancelEditCommand = new RelayCommand(_ => CancelEdit());
        DeleteTrainerCommand = new RelayCommand(_ => DeleteTrainer(), _ => Selected != null);
    }

    public void OnNavigatedTo() => Load();

    private void Load(int? selectId = null, bool keepSelection = true)
    {
        TryExecute(() =>
        {
            using var uow = new UnitOfWork();
            var trainers = uow.Trainers.GetAll(t => t.Workouts).OrderBy(t => t.FullName).ToList();
            // Загружаем записи, чтобы в карточке тренера были видны реальные значения занятости
            _ = uow.Workouts.GetAll(w => w.Bookings).ToList();
            var keepId = selectId ?? (keepSelection ? Selected?.Id : null);

            AllTrainers.Clear();
            foreach (var t in trainers) AllTrainers.Add(t);

            RefreshFilter();
            if (keepId is int id) SelectById(id);
            else if (!IsNewTrainer && Selected != null) Selected = null;
        }, "Не удалось загрузить тренеров");
    }

    private void SelectById(int id)
    {
        var trainer = AllTrainers.FirstOrDefault(t => t.Id == id);
        if (trainer != null) Selected = trainer;
    }

    private void LoadWorkouts(Trainer trainer)
    {
        TrainerWorkouts.Clear();
        foreach (var w in trainer.Workouts.OrderBy(w => w.StartTime).Take(8))
            TrainerWorkouts.Add(w);
        OnPropertyChanged(nameof(HasWorkouts));
    }

    private void StartNewTrainer()
    {
        IsNewTrainer = true;
        IsEditing = true;
        Selected = null;
        EditName = "";
        EditSpecialization = "";
        TrainerWorkouts.Clear();
        OnPropertyChanged(nameof(HasWorkouts));
        ClearStatus();
    }

    private void SaveTrainer()
    {
        if (string.IsNullOrWhiteSpace(EditName))
        {
            SetStatus("Укажите ФИО тренера", true);
            return;
        }
        if (string.IsNullOrWhiteSpace(EditSpecialization))
        {
            SetStatus("Укажите специализацию тренера", true);
            return;
        }

        var id = 0;
        var ok = TryExecute(() =>
        {
            using var uow = new UnitOfWork();
            if (IsNewTrainer)
            {
                var trainer = new Trainer
                {
                    FullName = EditName.Trim(),
                    Specialization = EditSpecialization.Trim()
                };
                uow.Trainers.Add(trainer);
                uow.Save();
                id = trainer.Id;
            }
            else
            {
                if (Selected == null)
                    throw new InvalidOperationException("Тренер не выбран");
                var trainer = uow.Trainers.GetAll().First(x => x.Id == Selected.Id);
                trainer.FullName = EditName.Trim();
                trainer.Specialization = EditSpecialization.Trim();
                uow.Save();
                id = trainer.Id;
            }
        }, "Не удалось сохранить тренера");

        if (!ok) return;
        IsNewTrainer = false;
        IsEditing = true;
        Load(id);
        SetStatus("Тренер сохранён");
    }

    private void CancelEdit()
    {
        IsEditing = false;
        IsNewTrainer = false;
        Selected = null;
        EditName = "";
        EditSpecialization = "";
        TrainerWorkouts.Clear();
        OnPropertyChanged(nameof(HasWorkouts));
        ClearStatus();
    }

    private void DeleteTrainer()
    {
        if (Selected == null) return;
        if (Selected.Workouts.Count > 0)
        {
            SetStatus("Нельзя удалить тренера, у которого есть занятия", true);
            return;
        }

        var name = Selected.FullName;
        if (MessageBox.Show($"Удалить тренера «{name}»?", "Подтверждение",
                MessageBoxButton.YesNo, MessageBoxImage.Warning) != MessageBoxResult.Yes)
            return;

        var ok = TryExecute(() =>
        {
            using var uow = new UnitOfWork();
            var trainer = uow.Trainers.GetAll().First(x => x.Id == Selected.Id);
            uow.Trainers.Remove(trainer);
            uow.Save();
        }, "Не удалось удалить тренера");

        if (!ok) return;
        IsEditing = false;
        IsNewTrainer = false;
        Selected = null;
        TrainerWorkouts.Clear();
        OnPropertyChanged(nameof(HasWorkouts));
        Load(keepSelection: false);
        SetStatus("Тренер удалён");
    }

    private bool FilterTrainer(object item)
    {
        if (item is not Trainer trainer) return false;
        var search = SearchText.Trim();
        return search.Length == 0 ||
               trainer.FullName.Contains(search, StringComparison.OrdinalIgnoreCase) ||
               trainer.Specialization.Contains(search, StringComparison.OrdinalIgnoreCase);
    }

    private void RefreshFilter()
    {
        TrainersView.Refresh();
        OnPropertyChanged(nameof(IsListEmpty));
    }
}
