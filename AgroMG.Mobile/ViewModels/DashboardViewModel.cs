using AgroMG.Mobile.Services;

namespace AgroMG.Mobile.ViewModels;

public sealed class DashboardViewModel : ViewModelBase
{
    private readonly ApiHealthService _apiHealthService;
    private string _connectionNotice = "Aún no se ha comprobado la conexión con la API.";
    private bool _isCheckingConnection;

    public DashboardViewModel(ApiHealthService apiHealthService)
    {
        _apiHealthService = apiHealthService;
        CheckConnectionCommand = new AsyncCommand(CheckConnectionAsync, () => !IsCheckingConnection);
    }

    public string Title => "AgroMG Control";
    public string Subtitle => "Control de remisiones, clientes y abonos";
    public string ConnectionNotice { get => _connectionNotice; private set => SetProperty(ref _connectionNotice, value); }
    public bool IsCheckingConnection
    {
        get => _isCheckingConnection;
        private set
        {
            if (SetProperty(ref _isCheckingConnection, value))
            {
                CheckConnectionCommand.NotifyCanExecuteChanged();
            }
        }
    }

    public AsyncCommand CheckConnectionCommand { get; }

    private async Task CheckConnectionAsync()
    {
        IsCheckingConnection = true;
        ConnectionNotice = "Comprobando conexión con la API y PostgreSQL...";

        try
        {
            var databaseConnected = await _apiHealthService.IsDatabaseConnectedAsync();
            ConnectionNotice = databaseConnected
                ? "API y base de datos conectadas."
                : "La API responde, pero no logra conectarse con PostgreSQL.";
        }
        catch (OperationCanceledException)
        {
            ConnectionNotice = "Se agotó el tiempo para conectar con la API. Revisa que esté iniciada y que el teléfono pueda acceder a la PC.";
        }
        catch (HttpRequestException)
        {
            ConnectionNotice = "No se pudo conectar con la API. Revisa la dirección, el certificado HTTPS y el firewall de la PC.";
        }
        catch (InvalidOperationException exception)
        {
            ConnectionNotice = exception.Message;
        }
        finally
        {
            IsCheckingConnection = false;
        }
    }
}
