using System.Collections.ObjectModel;
using System.Windows.Input;
using FitnessClub.Data;
using FitnessClub.Models;
using FitnessClub.Mvvm;
namespace FitnessClub.ViewModels;

public class TrainersViewModel : ObservableObject
{
    public ObservableCollection<Trainer> Trainers { get; } = new();
    private Trainer? _selected;
    public Trainer? Selected { get => _selected; set => Set(ref _selected, value); }
    private string _name = "";
    public string NewName { get => _name; set => Set(ref _name, value); }
    private string _spec = "";
    public string NewSpec { get => _spec; set => Set(ref _spec, value); }

    public ICommand AddCommand { get; }
    public ICommand DeleteCommand { get; }

    public TrainersViewModel()
    {
        AddCommand = new RelayCommand(_ => Add(), _ => !string.IsNullOrWhiteSpace(NewName));
        DeleteCommand = new RelayCommand(_ => Delete(), _ => Selected != null);
        Load();
    }

    private void Load()
    {
        using var uow = new UnitOfWork();
        Trainers.Clear();
        foreach (var t in uow.Trainers.GetAll()) Trainers.Add(t);
    }
    private void Add()
    {
        using var uow = new UnitOfWork();
        uow.Trainers.Add(new Trainer { FullName = NewName.Trim(), Specialization = NewSpec.Trim() });
        uow.Save(); NewName = NewSpec = ""; Load();
    }
    private void Delete()
    {
        using var uow = new UnitOfWork();
        var t = uow.Trainers.GetAll().First(x => x.Id == Selected!.Id);
        uow.Trainers.Remove(t);
        uow.Save(); Load();
    }
}
