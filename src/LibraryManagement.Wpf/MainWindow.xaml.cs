using System.Windows;
using LibraryManagement.Infrastructure.Repositories;
using LibraryManagement.Wpf.ViewModels;

namespace LibraryManagement.Wpf;

public partial class MainWindow : Window
{
    private readonly BooksViewModel _booksViewModel;

    public MainWindow()
    {
        InitializeComponent();

        var repo = new SqlBookRepository(App.LibraryConnectionString);
        _booksViewModel = new BooksViewModel(repo);
        DataContext = new MainViewModel(_booksViewModel);

        Loaded += OnLoaded;
    }

    private async void OnLoaded(object sender, RoutedEventArgs e)
    {
        await _booksViewModel.LoadAsync();
    }
}