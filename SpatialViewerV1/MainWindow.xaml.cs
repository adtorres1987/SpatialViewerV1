using System.IO;
using System.Windows;
using SpatialViewer.Models;
using Microsoft.Web.WebView2.Core;

namespace SpatialViewer
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {

        private const string VirtualHost = "app.local";
        private readonly AppSettings _settings;
        public MainWindow()
        {
            InitializeComponent();
            var settings = AppSettings.Load();
            Loaded += async (_, _) => await InitMapAsync();
        }
        private async Task InitMapAsync()
        {
            try
            {
                await MapView.EnsureCoreWebView2Async();

                var wwwroot = Path.Combine(AppContext.BaseDirectory, "wwwroot");
                MapView.CoreWebView2.SetVirtualHostNameToFolderMapping(
                    VirtualHost, wwwroot, CoreWebView2HostResourceAccessKind.Allow);

                MapView.CoreWebView2.Navigate($"http://{VirtualHost}/map.html");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Could not start WebView2: {ex.Message}");
            }
        }
    }
}