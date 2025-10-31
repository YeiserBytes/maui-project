using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using ecommerce.Models;

namespace ecommerce.ViewModels;

public sealed class ProductVm : INotifyPropertyChanged
{
    private ObservableCollection<ClsProductsBe> _products = [];
    private List<ClsProductsBe> _allProducts = [];
    private bool _isRefreshing;
    private bool _isBusy;
    private string _searchText = string.Empty;
    
    public ProductVm()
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
        
        LoadProducts();
    }

    public ObservableCollection<ClsProductsBe> Products 
    {
        get => _products;
        set => SetProperty(ref _products, value);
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

    public string SearchText 
    { 
        get => _searchText;
        set
        {
            if (SetProperty(ref _searchText, value))
            {
                FilterProducts(value);
            }
        }
    }

    public ICommand RefreshCommand { get; }

    private void LoadProducts()
    {
        _allProducts = new List<ClsProductsBe>
        {
            new()
            {
                ProductId = 0,
                Thumbnail = "https://cdn.dummyjson.com/product-images/furniture/annibale-colombo-bed/2.webp",
                Name = "Annibale Colombo Bed",
                Description = "The Annibale Colombo Bed is a luxurious and elegant bed frame, crafted with high-quality materials for a comfortable and stylish bedroom.",
                Date = DateTime.Now,
                Cost = 1628.30f,
                Price = 1899.99f,
                Stock = 88
            },
            new()
            {
                ProductId = 1,
                Thumbnail = "https://cdn.dummyjson.com/product-images/beauty/essence-mascara-lash-princess/1.webp",
                Name = "Essence Mascara Lash Princess",
                Description = "The Essence Mascara Lash Princess is a popular mascara known for its volumizing and lengthening effects. Achieve dramatic lashes with this long-lasting and cruelty-free formula.",
                Date = DateTime.Now,
                Cost = 10.48f,
                Price = 9.99f,
                Stock = 99
            },
            new()
            {
                ProductId = 2,
                Thumbnail = "https://cdn.dummyjson.com/product-images/beauty/eyeshadow-palette-with-mirror/1.webp",
                Name = "Eyeshadow Palette with Mirror",
                Description = "The Eyeshadow Palette with Mirror offers a versatile range of eyeshadow shades for creating stunning eye looks. With a built-in mirror, it's convenient for on-the-go makeup application.",
                Date = DateTime.Now,
                Cost = 18.19f,
                Price = 19.99f,
                Stock = 34
            },
            new()
            {
                ProductId = 3,
                Thumbnail = "https://cdn.dummyjson.com/product-images/beauty/powder-canister/1.webp",
                Name = "Powder Canister",
                Description = "The Powder Canister is a finely milled setting powder designed to set makeup and control shine. With a lightweight and translucent formula, it provides a smooth and matte finish.",
                Date = DateTime.Now,
                Cost = 9.84f,
                Price = 14.99f,
                Stock = 89
            },
            new()
            {
                ProductId = 4,
                Thumbnail = "https://cdn.dummyjson.com/product-images/beauty/red-lipstick/1.webp",
                Name = "Red Lipstick",
                Description = "The Red Lipstick is a classic and bold choice for adding a pop of color to your lips. With a creamy and pigmented formula, it provides a vibrant and long-lasting finish.",
                Date = DateTime.Now,
                Cost = 12.16f,
                Price = 12.99f,
                Stock = 91
            },
            new()
            {
                ProductId = 5,
                Thumbnail = "https://cdn.dummyjson.com/product-images/beauty/red-nail-polish/1.webp",
                Name = "Red Nail Polish",
                Description = "The Red Nail Polish offers a rich and glossy red hue for vibrant and polished nails. With a quick-drying formula, it provides a salon-quality finish at home.",
                Date = DateTime.Now,
                Cost = 11.44f,
                Price = 8.99f,
                Stock = 79
            },
            new()
            {
                ProductId = 6,
                Thumbnail = "https://cdn.dummyjson.com/product-images/fragrances/calvin-klein-ck-one/3.webp",
                Name = "Calvin Klein CK One",
                Description = "CK One by Calvin Klein is a classic unisex fragrance, known for its fresh and clean scent. It's a versatile fragrance suitable for everyday wear.",
                Date = DateTime.Now,
                Cost = 1.89f,
                Price = 49.99f,
                Stock = 29
            },
            new()
            {
                ProductId = 7,
                Thumbnail = "https://cdn.dummyjson.com/product-images/fragrances/chanel-coco-noir-eau-de/3.webp",
                Name = "Chanel Coco Noir Eau De",
                Description = "Coco Noir by Chanel is an elegant and mysterious fragrance, featuring notes of grapefruit, rose, and sandalwood. Perfect for evening occasions.",
                Date = DateTime.Now,
                Cost = 16.51f,
                Price = 129.99f,
                Stock = 58
            },
            new()
            {
                ProductId = 8,
                Thumbnail = "https://cdn.dummyjson.com/product-images/fragrances/dior-j'adore/2.webp",
                Name = "Dior J'adore",
                Description = "J'adore by Dior is a luxurious and floral fragrance, known for its blend of ylang-ylang, rose, and jasmine. It embodies femininity and sophistication.",
                Date = DateTime.Now,
                Cost = 14.72f,
                Price = 89.99f,
                Stock = 98
            },
            new()
            {
                ProductId = 9,
                Thumbnail = "https://cdn.dummyjson.com/product-images/fragrances/dolce-shine-eau-de/3.webp",
                Name = "Dolce Shine Eau de",
                Description = "Dolce Shine by Dolce & Gabbana is a vibrant and fruity fragrance, featuring notes of mango, jasmine, and blonde woods. It's a joyful and youthful scent.",
                Date = DateTime.Now,
                Cost = 69.37f,
                Price = 69.99f,
                Stock = 4
            },
            new()
            {
                ProductId = 10,
                Thumbnail = "https://cdn.dummyjson.com/product-images/fragrances/gucci-bloom-eau-de/2.webp",
                Name = "Gucci Bloom Eau de",
                Description = "Gucci Bloom by Gucci is a floral and captivating fragrance, with notes of tuberose, jasmine, and Rangoon creeper. It's a modern and romantic scent.",
                Date = DateTime.Now,
                Cost = 14.39f,
                Price = 79.99f,
                Stock = 91
            }
        };

        Products = new ObservableCollection<ClsProductsBe>(_allProducts);
    }

    private void FilterProducts(string? searchText)
    {
        var query = searchText?.Trim() ?? string.Empty;

        if (string.IsNullOrWhiteSpace(query))
        {
            Products = new ObservableCollection<ClsProductsBe>(_allProducts);
        }
        else
        {
            var filtered = _allProducts.Where(p =>
                p.Name.Contains(query, StringComparison.OrdinalIgnoreCase) ||
                p.Description.Contains(query, StringComparison.OrdinalIgnoreCase)
            ).ToList();

            Products = new ObservableCollection<ClsProductsBe>(filtered);
        }
    }

    private async Task OnRefresh()
    {
        if (IsBusy) return;

        try
        {
            IsBusy = true;
            IsRefreshing = true;

            await Task.Delay(1000); // Simular carga de red
            
            LoadProducts();
            SearchText = string.Empty;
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

    // INotifyPropertyChanged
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