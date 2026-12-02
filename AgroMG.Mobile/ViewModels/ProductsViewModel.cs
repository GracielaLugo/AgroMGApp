using System.Collections.ObjectModel;
using AgroMG.Domain.DTOs;
using AgroMG.Mobile.Services;

namespace AgroMG.Mobile.ViewModels;

public sealed class ProductsViewModel : ViewModelBase
{
    private readonly IProductService _service;
    private string _name = string.Empty;
    private string _presentation = string.Empty;
    private string _unit = string.Empty;
    private string _price = string.Empty;
    private string _errorMessage = string.Empty;
    private ProductDto? _selectedProduct;
    private bool _isBusy;

    public ProductsViewModel(IProductService service)
    {
        _service = service;
        LoadCommand = new AsyncCommand(LoadAsync, () => !IsBusy);
        SaveCommand = new AsyncCommand(SaveAsync, () => !IsBusy);
        DeactivateCommand = new AsyncCommand(DeactivateAsync, () => !IsBusy && SelectedProduct is not null);
        ClearCommand = new Command(ClearForm);
    }

    public ObservableCollection<ProductDto> Products { get; } = [];
    public AsyncCommand LoadCommand { get; }
    public AsyncCommand SaveCommand { get; }
    public AsyncCommand DeactivateCommand { get; }
    public Command ClearCommand { get; }
    public string Name { get => _name; set { if (SetProperty(ref _name, value)) SaveCommand.NotifyCanExecuteChanged(); } }
    public string Presentation { get => _presentation; set => SetProperty(ref _presentation, value); }
    public string Unit { get => _unit; set => SetProperty(ref _unit, value); }
    public string Price { get => _price; set => SetProperty(ref _price, value); }
    public string ErrorMessage { get => _errorMessage; private set => SetProperty(ref _errorMessage, value); }
    public bool IsBusy { get => _isBusy; private set { if (SetProperty(ref _isBusy, value)) { LoadCommand.NotifyCanExecuteChanged(); SaveCommand.NotifyCanExecuteChanged(); DeactivateCommand.NotifyCanExecuteChanged(); } } }
    public ProductDto? SelectedProduct
    {
        get => _selectedProduct;
        set
        {
            if (!SetProperty(ref _selectedProduct, value)) return;
            if (value is not null) { Name = value.Name; Presentation = value.Presentation; Unit = value.Unit; Price = value.SuggestedPrice.ToString("0.00", System.Globalization.CultureInfo.InvariantCulture); }
            DeactivateCommand.NotifyCanExecuteChanged();
        }
    }

    private async Task LoadAsync()
    {
        IsBusy = true;
        ErrorMessage = string.Empty;
        try { Products.Clear(); foreach (var product in await _service.GetAllAsync()) Products.Add(product); }
        catch (Exception exception) { ErrorMessage = exception.Message; }
        finally { IsBusy = false; }
    }

    private async Task SaveAsync()
    {
        if (string.IsNullOrWhiteSpace(Name))
        {
            ErrorMessage = "El nombre del producto es obligatorio.";
            return;
        }

        if (!decimal.TryParse(Price, System.Globalization.NumberStyles.Number, System.Globalization.CultureInfo.InvariantCulture, out var suggestedPrice) || suggestedPrice < 0)
        {
            ErrorMessage = "Escribe un precio válido usando punto decimal.";
            return;
        }

        IsBusy = true;
        ErrorMessage = string.Empty;
        try
        {
            var request = new SaveProductRequest(Name.Trim(), Presentation.Trim(), Unit.Trim(), suggestedPrice);
            if (SelectedProduct is null) await _service.CreateAsync(request);
            else await _service.UpdateAsync(SelectedProduct.Id, request);
            ClearForm();
            await LoadAsync();
        }
        catch (Exception exception) { ErrorMessage = exception.Message; }
        finally { IsBusy = false; }
    }

    private async Task DeactivateAsync()
    {
        if (SelectedProduct is null) return;
        IsBusy = true;
        ErrorMessage = string.Empty;
        try { await _service.DeactivateAsync(SelectedProduct.Id); ClearForm(); await LoadAsync(); }
        catch (Exception exception) { ErrorMessage = exception.Message; }
        finally { IsBusy = false; }
    }

    private void ClearForm() { SelectedProduct = null; Name = string.Empty; Presentation = string.Empty; Unit = string.Empty; Price = string.Empty; }
}
