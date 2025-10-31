using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using ecommerce.Models;

namespace ecommerce.ViewModels;

public sealed class ClientsVm : INotifyPropertyChanged
{
    private ObservableCollection<ClsClientsBe> _clients = [];
    private List<ClsClientsBe> _allClients = [];
    private bool _isRefreshing;
    private bool _isBusy;

    public ClientsVm()
    {
        RefreshCommand = new Command(async void () =>
        {
            try
            {
                await OnRefresh();
            }
            catch (Exception e)
            {
                System.Diagnostics.Debug.WriteLine($"Error al refrescar: {e.Message}");
            }
        }, () => !IsBusy);
        
        LoadClients();
    }
    
    public ObservableCollection<ClsClientsBe> Clients
    {
        get => _clients;
        set => SetProperty(ref _clients, value);
    }
    
    public bool IsRefreshing
    {
        get => _isRefreshing;
        set => SetProperty(ref _isRefreshing, value);
    }

    private bool IsBusy
    {
        get => _isBusy;
        set
        {
            if (SetProperty(ref _isBusy, value))
            {
                RefreshCanExecuteChanged();
            }
        }
    }
    
    public ICommand RefreshCommand { get; }

    private void LoadClients()
    {
        _allClients = new List<ClsClientsBe>
        {
            new()
            {
                ClientId = 0,
                Avatar = "",
                Name = "Juan",
                LastName = "Valdez Roa",
                Address = "C. Luis F. Thomén, #2",
                PhoneNumber = "8299611749",
                Date = new DateTime(2003, 07, 27),
                Mail = "yeiser192@gmail.com"
            },
            new()
            {
                ClientId = 1,
                Avatar = "",
                Name = "Yeiser Heriel",
                LastName = "Jimenez Roa",
                Address = "Av. Jose Washington, #2",
                PhoneNumber = "8091112233",
                Date = new DateTime(1995, 12, 15),
                Mail = "juan.valdez@mail.com"
            },
            new()
            {
                ClientId = 2,
                Avatar = "https://avatar.iran.liara.run/public/11",
                Name = "María",
                LastName = "Gómez Pérez",
                Address = "Av. Los Próceres #45",
                PhoneNumber = "8095551234",
                Date = new DateTime(1992, 4, 22),
                Mail = "maria.gomez@mail.com",
            },
            new()
            {
                ClientId = 3,
                Avatar = "https://avatar.iran.liara.run/public/77",
                Name = "Carlos",
                LastName = "Hernández Díaz",
                Address = "Calle Duarte #101",
                PhoneNumber = "8293339988",
                Date = new DateTime(1987, 9, 10),
                Mail = "carlos.hdz@mail.com",
            },
            new()
            {
                ClientId = 4,
                Avatar = "https://avatar.iran.liara.run/public/32",
                Name = "Ana",
                LastName = "Rodríguez Núñez",
                Address = "Calle Las Rosas #3",
                PhoneNumber = "8492213344",
                Date = new DateTime(1999, 2, 15),
                Mail = "ana.rod@mail.com",
            },
            new()
            {
                ClientId = 5,
                Avatar = "https://avatar.iran.liara.run/public/58",
                Name = "Miguel",
                LastName = "Santos Mejía",
                Address = "Residencial Los Olivos, Apto 4B",
                PhoneNumber = "8294445555",
                Date = new DateTime(1990, 7, 1),
                Mail = "miguel.santos@mail.com",
            },
            new()
            {
                ClientId = 6,
                Avatar = "https://avatar.iran.liara.run/public/16",
                Name = "Laura",
                LastName = "Martínez Reyes",
                Address = "Calle 27 de Febrero #89",
                PhoneNumber = "8097778888",
                Date = new DateTime(1996, 5, 11),
                Mail = "laura.mtz@mail.com",
            },
            new()
            {
                ClientId = 7,
                Avatar = "https://avatar.iran.liara.run/public/65",
                Name = "José",
                LastName = "Ramírez Castillo",
                Address = "Urbanización Las Palmas #23",
                PhoneNumber = "8493331122",
                Date = new DateTime(1985, 11, 8),
                Mail = "jose.ramirez@mail.com",
            },
            new()
            {
                ClientId = 8,
                Avatar = "https://avatar.iran.liara.run/public/95",
                Name = "Patricia",
                LastName = "Luna Fernández",
                Address = "Calle 8, Villa Mella",
                PhoneNumber = "8298887777",
                Date = new DateTime(2000, 3, 19),
                Mail = "patricia.luna@mail.com",
            },
            new()
            {
                ClientId = 9,
                Avatar = "https://avatar.iran.liara.run/public/24",
                Name = "Fernando",
                LastName = "Castro Gil",
                Address = "Calle Las Américas #12",
                PhoneNumber = "8491002233",
                Date = new DateTime(1993, 10, 3),
                Mail = "fernando.castro@mail.com",
            },
            new()
            {
                ClientId = 10,
                Avatar = "https://avatar.iran.liara.run/public/74",
                Name = "Isabella",
                LastName = "Moreno Soto",
                Address = "Av. Central #54",
                PhoneNumber = "8295432123",
                Date = new DateTime(1998, 6, 25),
                Mail = "isabella.moreno@mail.com",
            }
        };
        
        Clients = new ObservableCollection<ClsClientsBe>(_allClients);
    }
    
    private async Task OnRefresh()
    {
        if (IsBusy) return;

        try
        {
            IsBusy = true;
            IsRefreshing = true;

            await Task.Delay(1000);

            LoadClients();
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Error al refrescar: {ex.Message}");
        }
        finally
        {
            IsBusy = false;
            IsRefreshing = false;
        }
    }

    private void RefreshCanExecuteChanged()
    {
        (RefreshCommand as Command)?.ChangeCanExecute();
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    private void OnPropertyChanged([CallerMemberName] string propertyName = "")
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }

    private bool SetProperty<T>(ref T field, T value, [CallerMemberName] string propertyName = "")
    {
        if (EqualityComparer<T>.Default.Equals(field, value))
            return false;
        
        field = value;
        OnPropertyChanged(propertyName);
        return true;
    }
}