using System.IO;
using System.Windows;
using Microsoft.Extensions.Configuration;

namespace LibraryManagement.Wpf;

public partial class App : Application
{
    public static string LibraryConnectionString { get; private set; } = string.Empty;

    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        var configuration = new ConfigurationBuilder()
            .SetBasePath(AppContext.BaseDirectory)
            .AddJsonFile("appsettings.json", optional: true, reloadOnChange: false)
            
            .Build();

        var connStr = configuration.GetConnectionString("LibraryDb");
        if (string.IsNullOrWhiteSpace(connStr))
        {
            MessageBox.Show(
                "Thiếu ConnectionStrings:LibraryDb. Hãy tạo src/LibraryManagement.Wpf/appsettings.json từ appsettings.Example.json hoặc đặt biến môi trường ConnectionStrings__LibraryDb.",
                "Lỗi cấu hình",
                MessageBoxButton.OK,
                MessageBoxImage.Error);
            Shutdown(-1);
            return;
        }

        LibraryConnectionString = connStr;
    }
}