using System.Text;
using System.Windows;
using Axiom.DataServices.Interfaces;
using Serilog;
using Axiom.App.Services;

namespace Axiom.App;

/// <summary>
/// Interaction logic for MainWindow.xaml
/// </summary>
public partial class MainWindow : Window
{
    private readonly IProductDataService _productDataService;
    private readonly AuthService _authService;

    public MainWindow(IProductDataService productDataService, AuthService authService)
    {
        InitializeComponent();
        _productDataService = productDataService;
        _authService = authService;
        
        Loaded += MainWindow_Loaded;
    }

    private async void LogoutButton_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            await _authService.LogoutAsync();
            MessageBox.Show("Logged out successfully.");
            
            // Restart or Shutdown
            Application.Current.Shutdown();
        }
        catch (Exception ex)
        {
            Log.Error(ex, "Error during logout");
            MessageBox.Show($"Error during logout: {ex.Message}");
        }
    }

    private async void MainWindow_Loaded(object sender, RoutedEventArgs e)
    {
        try
        {
            Log.Information("MainWindow loaded, fetching products...");
            // Example of gathering data through the DataService
            var products = await _productDataService.GetAllAsync();
            Log.Information("Fetched {Count} products", products?.Count() ?? 0);
            
            // In a real app, you would bind this to a UI element
        }
        catch (Exception ex)
        {
            Log.Error(ex, "Error fetching products");
        }
    }
}