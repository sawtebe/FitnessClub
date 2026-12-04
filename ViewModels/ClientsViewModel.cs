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

public class ClientsViewModel : PageViewModel, INavigationAware
{
    public ObservableCollection<Client> AllClients { get; } = new();
    public ICollectionView ClientsView { get; }
    public ObservableCollection<MembershipType> Types { get; } = new();
    public ObservableCollection<Membership> History { get; } = new();
    public ObservableCollection<string> StatusFilters { get; } = new()
    {
        "Все", "С активным абонементом", "Без абонемента"
    };

    private Client? _selected;
    public Client? Selected
    {
        get => _selected;
        set
        {
            if (!Set(ref _selected, value)) return;
            if (value != null)
            {
                IsNewClient = false;
                IsEditing = true;
                EditName = value.FullName;
                EditPhone = value.Phone;
                SelectedType ??= DefaultType;
                LoadHistory(value);
            }
            OnPropertyChanged(nameof(HasSelectedClient));
            OnPropertyChanged(nameof(IsMembershipPanelVisible));
            OnPropertyChanged(nameof(EditorTitle));
            CommandManager.InvalidateRequerySuggested();
        }
    }

    private MembershipType? _selectedType;
    public MembershipType? SelectedType
    {
        get => _selectedType;
        set
        {
            if (!Set(ref _selectedType, value)) return;
            OnPropertyChanged(nameof(MembershipPreview));
            CommandManager.InvalidateRequerySuggested();
        }
    }

    private DateTime? _startDate = DateTime.Today;
    public DateTime? StartDate
    {
        get => _startDate;
        set
        {
            if (!Set(ref _startDate, value)) return;
            OnPropertyChanged(nameof(MembershipPreview));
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

    private string _statusFilter = "Все";
    public string StatusFilter
    {
        get => _statusFilter;
        set
        {
            if (Set(ref _statusFilter, value)) RefreshFilter();
        }
    }

    private bool _isEditing;
    public bool IsEditing
    {
        get => _isEditing;
        set => Set(ref _isEditing, value);
    }

    private bool _isNewClient;
    public bool IsNewClient
    {
        get => _isNewClient;
        set
        {
            if (!Set(ref _isNewClient, value)) return;
            OnPropertyChanged(nameof(IsMembershipPanelVisible));
            OnPropertyChanged(nameof(EditorTitle));
        }
    }

    private string _editName = "";
    public string EditName
    {
        get => _editName;
        set => Set(ref _editName, value);
    }

    private string _editPhone = "";
    public string EditPhone
    {
        get => _editPhone;
        set => Set(ref _editPhone, value);
    }

    private MembershipType? DefaultType =>
        Types.FirstOrDefault(t => t.DurationDays == 30) ?? Types.FirstOrDefault();

    public bool HasSelectedClient => Selected != null;
    public bool IsMembershipPanelVisible => Selected != null && !IsNewClient;
    public string EditorTitle => IsNewClient ? "Новый клиент" : "Карточка клиента";
    public bool IsListEmpty => ClientsView.IsEmpty;
    public bool HasHistory => History.Count > 0;

    public string MembershipPreview
    {
        get
        {
            if (SelectedType == null) return "Выберите тип абонемента";
            var start = (StartDate ?? DateTime.Today).Date;
            var end = start.AddDays(Math.Max(0, SelectedType.DurationDays - 1));
            return $"{SelectedType.DurationDays} дн. • {SelectedType.Price:N0} ₽ • до {end:dd.MM.yyyy}";
        }
    }

    public ICommand RefreshCommand { get; }
    public ICommand NewClientCommand { get; }
    public ICommand SaveClientCommand { get; }
    public ICommand CancelEditCommand { get; }
    public ICommand DeleteClientCommand { get; }
    public ICommand SellMembershipCommand { get; }

    public ClientsViewModel()
    {
        ClientsView = CollectionViewSource.GetDefaultView(AllClients);
        ClientsView.Filter = FilterClient;

        RefreshCommand = new RelayCommand(_ =>
        {
            Load();
            SetStatus("Список клиентов обновлён");
        });
        NewClientCommand = new RelayCommand(_ => StartNewClient());
        SaveClientCommand = new RelayCommand(_ => SaveClient());
        CancelEditCommand = new RelayCommand(_ => CancelEdit());
        DeleteClientCommand = new RelayCommand(_ => DeleteClient(), _ => Selected != null);
        SellMembershipCommand = new RelayCommand(_ => SellMembership(), _ => Selected != null && SelectedType != null);
    }

    public void OnNavigatedTo() => Load();

    private void Load(int? selectId = null, bool keepSelection = true)
    {
        TryExecute(() =>
        {
            using var uow = new UnitOfWork();
            var clients = uow.Clients.GetAll(c => c.Memberships).OrderBy(c => c.FullName).ToList();
            var types = uow.MembershipTypes.GetAll().OrderBy(t => t.Price).ToList();
            var keepId = selectId ?? (keepSelection ? Selected?.Id : null);

            AllClients.Clear();
            Types.Clear();
            foreach (var t in types) Types.Add(t);
            foreach (var c in clients)
            {
                foreach (var m in c.Memberships)
                    m.MembershipType = types.FirstOrDefault(t => t.Id == m.MembershipTypeId);
                AllClients.Add(c);
            }

            RefreshFilter();
            if (keepId is int id) SelectById(id);
            else if (!IsNewClient && Selected != null) Selected = null;
        }, "Не удалось загрузить клиентов");
    }

    private void SelectById(int id)
    {
        var client = AllClients.FirstOrDefault(c => c.Id == id);
        if (client != null) Selected = client;
    }

    private void LoadHistory(Client client)
    {
        History.Clear();
        foreach (var m in client.Memberships.OrderByDescending(m => m.StartDate))
            History.Add(m);
        OnPropertyChanged(nameof(HasHistory));
    }

    private void StartNewClient()
    {
        IsNewClient = true;
        IsEditing = true;
        Selected = null;
        EditName = "";
        EditPhone = "";
        SelectedType = DefaultType;
        StartDate = DateTime.Today;
        History.Clear();
        OnPropertyChanged(nameof(HasHistory));
        ClearStatus();
    }

    private void SaveClient()
    {
        if (string.IsNullOrWhiteSpace(EditName))
        {
            SetStatus("Укажите ФИО клиента", true);
            return;
        }

        var id = 0;
        var ok = TryExecute(() =>
        {
            using var uow = new UnitOfWork();
            if (IsNewClient)
            {
                var client = new Client
                {
                    FullName = EditName.Trim(),
                    Phone = EditPhone.Trim(),
                    RegisteredAt = DateTime.Now
                };
                uow.Clients.Add(client);
                uow.Save();
                id = client.Id;
            }
            else
            {
                if (Selected == null)
                    throw new InvalidOperationException("Клиент не выбран");
                var client = uow.Clients.GetAll().First(x => x.Id == Selected.Id);
                client.FullName = EditName.Trim();
                client.Phone = EditPhone.Trim();
                uow.Save();
                id = client.Id;
            }
        }, "Не удалось сохранить клиента");

        if (!ok) return;
        IsNewClient = false;
        IsEditing = true;
        Load(id);
        SetStatus("Клиент сохранён");
    }

    private void CancelEdit()
    {
        IsEditing = false;
        IsNewClient = false;
        Selected = null;
        EditName = "";
        EditPhone = "";
        History.Clear();
        OnPropertyChanged(nameof(HasHistory));
        ClearStatus();
    }

    private void DeleteClient()
    {
        if (Selected == null) return;
        var name = Selected.FullName;
        if (MessageBox.Show($"Удалить клиента «{name}»?\nВместе с ним удалятся его абонементы и записи на занятия.",
                "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Warning) != MessageBoxResult.Yes)
            return;

        var ok = TryExecute(() =>
        {
            using var uow = new UnitOfWork();
            var client = uow.Clients.GetAll().First(x => x.Id == Selected.Id);
            uow.Clients.Remove(client);
            uow.Save();
        }, "Не удалось удалить клиента");

        if (!ok) return;
        IsEditing = false;
        IsNewClient = false;
        Selected = null;
        History.Clear();
        OnPropertyChanged(nameof(HasHistory));
        Load(keepSelection: false);
        SetStatus("Клиент удалён");
    }

    private void SellMembership()
    {
        if (Selected == null || SelectedType == null)
        {
            SetStatus("Выберите клиента и тип абонемента", true);
            return;
        }
        if (StartDate == null)
        {
            SetStatus("Укажите дату начала абонемента", true);
            return;
        }
        if (StartDate.Value.Date < DateTime.Today)
        {
            SetStatus("Дата начала не может быть в прошлом", true);
            return;
        }

        var clientId = Selected.Id;
        var typeName = SelectedType.Name;
        var ok = TryExecute(() =>
        {
            using var uow = new UnitOfWork();
            var client = uow.Clients.GetAll().First(x => x.Id == clientId);
            var type = uow.MembershipTypes.GetAll().First(t => t.Id == SelectedType.Id);
            uow.Memberships.Add(MembershipFactory.Create(client, type, StartDate));
            uow.Save();
        }, "Не удалось оформить абонемент");

        if (!ok) return;
        Load(clientId);
        SetStatus($"Абонемент «{typeName}» оформлен");
    }

    private bool FilterClient(object item)
    {
        if (item is not Client client) return false;

        var search = SearchText.Trim();
        if (search.Length > 0 &&
            !client.FullName.Contains(search, StringComparison.OrdinalIgnoreCase) &&
            !client.Phone.Contains(search, StringComparison.OrdinalIgnoreCase))
            return false;

        return StatusFilter switch
        {
            "С активным абонементом" => client.HasActiveMembership,
            "Без абонемента" => !client.HasActiveMembership,
            _ => true
        };
    }

    private void RefreshFilter()
    {
        ClientsView.Refresh();
        OnPropertyChanged(nameof(IsListEmpty));
    }
}
