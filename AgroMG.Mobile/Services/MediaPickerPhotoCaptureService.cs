namespace AgroMG.Mobile.Services;

public sealed class MediaPickerPhotoCaptureService : IPhotoCaptureService
{
    public Task<FileResult?> CaptureAsync() => MediaPicker.Default.CapturePhotoAsync();
}
