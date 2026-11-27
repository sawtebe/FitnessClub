using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Input;
using FitnessClub.Data;
using FitnessClub.Models;
using FitnessClub.Mvvm;
using FitnessClub.Patterns;
namespace FitnessClub.ViewModels;

public class ClientsViewModel : ObservableObject
{
    public ObservableCollection<Client> Clients { get; } = new();
    public ObservableCollection<MembershipType> Types { get; } = new();

    private Client? _selected;
    public Client? Selected { get => _selected; set => Set(ref _selected, value); }
    private MembershipType? _selectedType;
    public MembershipType? SelectedType { get => _selectedType; set => Set(ref _selectedType, value); }
    private string _name = "";
    public string NewName { get => _name; set => Set(ref _name, value); }
    private string _phone = "";
    public string NewPhone { get => _phone; set => Set(ref _phone, value); }

    public ICommand AddCommand { get; }
    public ICommand DeleteCommand { get; }
    public ICommand SellCommand { get; }

    public ClientsViewModel()
    {
        AddCommand = new RelayCommand(_ => Add(), _ => !string.IsNullOrWhiteSpace(NewName));
        DeleteCommand = new RelayCommand(_ => Delete(), _ => Selected != null);
        SellCommand = new RelayCommand(_ => Sell(), _ => Selected != null && SelectedType != null);
        Load();
    }

    private void Load()
    {
        using var uow = new UnitOfWork();
        Clients.Clear(); Types.Clear();
        foreach (var t in uow.MembershipTypes.GetAll()) Types.Add(t);
        foreach (var c in uow.Clients.GetAll(c => c.Memberships))
        {
            foreach (var m in c.Memberships) m.MembershipType = Types.First(t => t.Id == m.MembershipTypeId);
            Clients.Add(c);
        }
    }

    private void Add()
    {
        using var uow = new UnitOfWork();
        uow.Clients.Add(new Client { FullName = NewName.Trim(), Phone = NewPhone.Trim() });
        uow.Save();
        NewName = NewPhone = "";
        Load();
    }

    private void Delete()
    {
        if (MessageBox.Show("Удалить клиента?", "Подтверждение", MessageBoxButton.YesNo) != MessageBoxResult.Yes) return;
        using var uow = new UnitOfWork();
        var c = uow.Clients.GetAll().First(x => x.Id == Selected!.Id);
        uow.Clients.Remove(c);
        uow.Save();
        Load();
    }

    private void Sell()
    {
        using var uow = new UnitOfWork();
        uow.Memberships.Add(MembershipFactory.Create(Selected!, SelectedType!));
        uow.Save();
        Load();
    }
}
