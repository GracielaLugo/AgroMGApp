using System.Collections.ObjectModel;
using AgroMG.Domain.DTOs;
using AgroMG.Mobile.Services;

namespace AgroMG.Mobile.ViewModels;

public sealed class ClientsViewModel : ViewModelBase
{
    private readonly IClientService _service;
    private string _name = string.Empty;
    private string _rfc = string.Empty;
    private string _address = string.Empty;
    private string _phone = string.Empty;
    private string _errorMessage = string.Empty;
    private ClientDto? _selectedClient;
    private bool _isBusy;

    public ClientsViewModel(IClientService service)
    {
        _service = service;
        LoadCommand = new AsyncCommand(LoadAsync, () => !IsBusy);
        SaveCommand = new AsyncCommand(SaveAsync, () => !IsBusy);
        DeactivateCommand = new AsyncCommand(DeactivateAsync, () => !IsBusy && SelectedClient is not null);
        ClearCommand = new Command(ClearForm);
    }

    public ObservableCollection<ClientDto> Clients { get; } = [];
    public AsyncCommand LoadCommand { get; }
    public AsyncCommand SaveCommand { get; }
    public AsyncCommand DeactivateCommand { get; }
    public Command ClearCommand { get; }
    public string Name { get => _name; set { if (SetProperty(ref _name, value)) SaveCommand.NotifyCanExecuteChanged(); } }
    public string Rfc { get => _rfc; set => SetProperty(ref _rfc, value); }
    public string Address { get => _address; set => SetProperty(ref _address, value); }
    public string Phone { get => _phone; set => SetProperty(ref _phone, value); }
    public string ErrorMessage { get => _errorMessage; private set => SetProperty(ref _errorMessage, value); }
    public bool IsBusy { get => _isBusy; private set { if (SetProperty(ref _isBusy, value)) { LoadCommand.NotifyCanExecuteChanged(); SaveCommand.NotifyCanExecuteChanged(); DeactivateCommand.NotifyCanExecuteChanged(); } } }
    public ClientDto? SelectedClient
    {
        get => _selectedClient;
        set
        {
            if (!SetProperty(ref _selectedClient, value)) return;
            if (value is not null) { Name = value.Name; Rfc = value.Rfc ?? string.Empty; Address = value.Address; Phone = value.Phone; }
            DeactivateCommand.NotifyCanExecuteChanged();
        }
    }

    private async Task LoadAsync()
    {
        IsBusy = true;
        ErrorMessage = string.Empty;
        try
        {
            Clients.Clear();
            foreach (var client in await _service.GetAllAsync()) Clients.Add(client);
        }
        catch (Exception exception) { ErrorMessage = exception.Message; }
        finally { IsBusy = false; }
    }

    private async Task SaveAsync()
    {
        if (string.IsNullOrWhiteSpace(Name))
        {
            ErrorMessage = "El nombre del cliente es obligatorio.";
            return;
        }

        IsBusy = true;
        ErrorMessage = string.Empty;
        try
        {
            var request = new SaveClientRequest(Name.Trim(), string.IsNullOrWhiteSpace(Rfc) ? null : Rfc.Trim(), Address.Trim(), Phone.Trim());
            if (SelectedClient is null) await _service.CreateAsync(request);
            else await _service.UpdateAsync(SelectedClient.Id, request);
            ClearForm();
            await LoadAsync();
        }
        catch (Exception exception) { ErrorMessage = exception.Message; }
        finally { IsBusy = false; }
    }

    private async Task DeactivateAsync()
    {
        if (SelectedClient is null) return;
        IsBusy = true;
        ErrorMessage = string.Empty;
        try { await _service.DeactivateAsync(SelectedClient.Id); ClearForm(); await LoadAsync(); }
        catch (Exception exception) { ErrorMessage = exception.Message; }
        finally { IsBusy = false; }
    }

    private void ClearForm() { SelectedClient = null; Name = string.Empty; Rfc = string.Empty; Address = string.Empty; Phone = string.Empty; }
}
