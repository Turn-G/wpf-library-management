using LibraryManagement.Wpf.Commands;

namespace LibraryManagement.Wpf.ViewModels;

public sealed class MainViewModel : ObservableObject
{
    private readonly BooksViewModel _booksViewModel;
    private ObservableObject _currentViewModel;

    public ObservableObject CurrentViewModel
    {
        get => _currentViewModel;
        set => SetProperty(ref _currentViewModel, value);
    }

    public RelayCommand ShowBooksCommand { get; }
    public RelayCommand ShowReadersCommand { get; }
    public RelayCommand ShowLoansCommand { get; }

    public MainViewModel(BooksViewModel booksViewModel)
    {
        _booksViewModel = booksViewModel;
        _currentViewModel = _booksViewModel;

        ShowBooksCommand = new RelayCommand(_ => CurrentViewModel = _booksViewModel);
        // Hai nút này tạm để trống, khi tạo ReadersViewModel / LoansViewModel thì gán vào
        ShowReadersCommand = new RelayCommand(_ => { }, _ => false);
        ShowLoansCommand = new RelayCommand(_ => { }, _ => false);
    }
}