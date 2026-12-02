namespace AgroMG.Mobile.Services;

public interface IPhotoCaptureService
{
    Task<FileResult?> CaptureAsync();
}
