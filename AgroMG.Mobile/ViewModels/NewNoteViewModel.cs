using AgroMG.Mobile.Services;

namespace AgroMG.Mobile.ViewModels;

public sealed class NewNoteViewModel : ViewModelBase
{
    private readonly IPhotoCaptureService _photoCaptureService;
    private string _folio = string.Empty;
    private string _clientName = string.Empty;
    private string _declaredTotal = string.Empty;
    private string _photoStatus = "Sin fotografía seleccionada";
    private bool _isBusy;

    public NewNoteViewModel(IPhotoCaptureService photoCaptureService)
    {
        _photoCaptureService = photoCaptureService;
        CapturePhotoCommand = new AsyncCommand(CapturePhotoAsync, () => !IsBusy);
    }

    public AsyncCommand CapturePhotoCommand { get; }
    public string Folio { get => _folio; set => SetProperty(ref _folio, value); }
    public string ClientName { get => _clientName; set => SetProperty(ref _clientName, value); }
    public string DeclaredTotal { get => _declaredTotal; set => SetProperty(ref _declaredTotal, value); }
    public string PhotoStatus { get => _photoStatus; private set => SetProperty(ref _photoStatus, value); }
    public bool IsBusy { get => _isBusy; private set { if (SetProperty(ref _isBusy, value)) CapturePhotoCommand.NotifyCanExecuteChanged(); } }

    private async Task CapturePhotoAsync()
    {
        IsBusy = true;
        try
        {
            var photo = await _photoCaptureService.CaptureAsync();
            PhotoStatus = photo is null
                ? "No se tomó ninguna fotografía."
                : $"Fotografía capturada: {photo.FileName}. Aún no se ha enviado para reconocimiento.";
        }
        catch (Exception exception)
        {
            PhotoStatus = $"No se pudo abrir la cámara: {exception.Message}";
        }
        finally
        {
            IsBusy = false;
        }
    }
}
