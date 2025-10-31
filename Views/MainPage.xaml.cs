using ecommerce.ViewModels;

namespace ecommerce.Views;

public partial class MainPage
{
    private CancellationTokenSource? _searchCts;
    
    public MainPage()
    {
        InitializeComponent();
        BindingContext = new ProductVm();
        
        SizeChanged += OnSizeChanged;
    }

    private void OnSizeChanged(object? sender, EventArgs e)
    {
        if (DtgProducts.ItemsLayout is not GridItemsLayout grid) return;
        
        var span = Width switch
        {
            < 500 => 2,
            < 900 => 3,
            _ => 4
        };
        
        if (grid.Span != span) 
            grid.Span = span;
    }

    private async void OnSearchTextChanged(object sender, TextChangedEventArgs e)
    {
        try
        {
            await _searchCts?.CancelAsync()!;
            _searchCts = new CancellationTokenSource();
            var token = _searchCts.Token;

            try
            {
                await Task.Delay(300, token);

                if (BindingContext is ProductVm viewModel && sender is SearchBar searchBar)
                {
                    viewModel.SearchText = searchBar.Text;
                }
            }
            catch (TaskCanceledException exception)
            {
                System.Diagnostics.Debug.WriteLine($"Error al refrescar: {exception.Message}");
            }
        }
        catch (Exception exception)
        {
            System.Diagnostics.Debug.WriteLine($"Error al refrescar: {exception.Message}");         
        }
    }

    protected override void OnDisappearing()
    {
        base.OnDisappearing();
        _searchCts?.Cancel();
        _searchCts?.Dispose();
    }
}