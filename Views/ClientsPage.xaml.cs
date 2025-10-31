using ecommerce.ViewModels;

namespace ecommerce.Views;

public partial class ClientsPage
{
    public ClientsPage()
    {
        InitializeComponent();
        BindingContext = new ClientsVm();
        
        SizeChanged += OnSizeChanged;
    }
    
    private void OnSizeChanged(object? sender, EventArgs e)
    {
        if (DtgClients.ItemsLayout is not GridItemsLayout grid) return;
        
        var span = Width switch
        {
            < 500 => 2,
            < 900 => 3,
            _ => 4
        };
        
        if (grid.Span != span) 
            grid.Span = span;
    }
}