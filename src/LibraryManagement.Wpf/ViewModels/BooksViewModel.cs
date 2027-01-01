using System.Collections.ObjectModel;
using LibraryManagement.Domain.Entities;
using LibraryManagement.Domain.Interfaces;
using LibraryManagement.Wpf.Commands;

namespace LibraryManagement.Wpf.ViewModels;

public sealed class BooksViewModel : ObservableObject
{
    private readonly IBookRepository _bookRepository;

    private string _searchText = string.Empty;
    private Book? _selectedBook;
    private Book _draftBook = new() { TotalCopies = 1, AvailableCopies = 1 };
    private string _statusMessage = "Sẵn sàng.";
    private string _errorMessage = string.Empty;
    private bool _isBusy;

    public ObservableCollection<Book> Books { get; } = new();

    public string SearchText
    {
        get => _searchText;
        set
        {
            if (SetProperty(ref _searchText, value))
                _ = LoadAsync();
        }
    }

    public Book? SelectedBook
    {
        get => _selectedBook;
        set
        {
            if (!SetProperty(ref _selectedBook, value))
                return;

            DraftBook = value is null
                ? new Book { TotalCopies = 1, AvailableCopies = 1 }
                : CloneBook(value);

            ErrorMessage = string.Empty;
            DeleteCommand.RaiseCanExecuteChanged();
        }
    }

    public Book DraftBook
    {
        get => _draftBook;
        set => SetProperty(ref _draftBook, value);
    }

    public string StatusMessage
    {
        get => _statusMessage;
        set => SetProperty(ref _statusMessage, value);
    }

    public string ErrorMessage
    {
        get => _errorMessage;
        set => SetProperty(ref _errorMessage, value);
    }

    public bool IsBusy
    {
        get => _isBusy;
        set
        {
            if (SetProperty(ref _isBusy, value))
                RaiseCommandStates();
        }
    }

    public AsyncRelayCommand LoadCommand { get; }
    public RelayCommand NewCommand { get; }
    public AsyncRelayCommand SaveCommand { get; }
    public AsyncRelayCommand DeleteCommand { get; }

    public BooksViewModel(IBookRepository bookRepository)
    {
        _bookRepository = bookRepository;

        LoadCommand = new AsyncRelayCommand(() => LoadAsync(), () => !IsBusy);
        NewCommand = new RelayCommand(_ => StartNewBook(), _ => !IsBusy);
        SaveCommand = new AsyncRelayCommand(SaveAsync, () => !IsBusy);
        DeleteCommand = new AsyncRelayCommand(DeleteAsync, () => !IsBusy && SelectedBook is not null);
    }

    public async Task LoadAsync()
    {
        IsBusy = true;
        ErrorMessage = string.Empty;

        try
        {
            var items = await _bookRepository.SearchAsync(SearchText);
            var previousId = SelectedBook?.Id;

            Books.Clear();
            foreach (var item in items)
                Books.Add(item);

            SelectedBook = previousId.HasValue
                ? Books.FirstOrDefault(b => b.Id == previousId.Value)
                : null;

            StatusMessage = $"Đã tải {Books.Count} đầu sách.";
        }
        catch (Exception ex)
        {
            ErrorMessage = $"Không tải được danh sách: {ex.Message}";
            StatusMessage = "Lỗi tải dữ liệu.";
        }
        finally
        {
            IsBusy = false;
        }
    }

    private void StartNewBook()
    {
        SelectedBook = null;
        DraftBook = new Book { TotalCopies = 1, AvailableCopies = 1 };
        ErrorMessage = string.Empty;
        StatusMessage = "Đang nhập đầu sách mới.";
    }

    private async Task SaveAsync()
    {
        var validationError = ValidateDraft(DraftBook);
        if (validationError is not null)
        {
            ErrorMessage = validationError;
            return;
        }

        IsBusy = true;
        ErrorMessage = string.Empty;

        try
        {
            if (DraftBook.Id == 0)
            {
                await _bookRepository.AddAsync(DraftBook);
                StatusMessage = $"Đã thêm sách {DraftBook.Code}.";
            }
            else
            {
                await _bookRepository.UpdateAsync(DraftBook);
                StatusMessage = $"Đã cập nhật sách {DraftBook.Code}.";
            }

            await LoadAsync();
        }
        catch (Exception ex)
        {
            ErrorMessage = $"Lưu thất bại (kiểm tra trùng mã sách hoặc ràng buộc SQL): {ex.Message}";
            StatusMessage = "Lỗi khi lưu.";
        }
        finally
        {
            IsBusy = false;
        }
    }

    private async Task DeleteAsync()
    {
        if (SelectedBook is null) return;

        IsBusy = true;
        ErrorMessage = string.Empty;

        try
        {
            await _bookRepository.SoftDeleteAsync(SelectedBook.Id);
            StatusMessage = $"Đã xóa mềm sách {SelectedBook.Code}.";
            StartNewBook();
            await LoadAsync();
        }
        catch (Exception ex)
        {
            ErrorMessage = $"Xóa thất bại: {ex.Message}";
        }
        finally
        {
            IsBusy = false;
        }
    }

    private static string? ValidateDraft(Book book)
    {
        if (string.IsNullOrWhiteSpace(book.Code))
            return "Mã sách không được để trống.";
        if (string.IsNullOrWhiteSpace(book.Title))
            return "Tên sách không được để trống.";
        if (string.IsNullOrWhiteSpace(book.Author))
            return "Tác giả không được để trống.";
        if (book.TotalCopies < 0)
            return "Tổng số bản phải >= 0.";
        if (book.AvailableCopies < 0)
            return "Số bản khả dụng phải >= 0.";
        if (book.AvailableCopies > book.TotalCopies)
            return "Số bản khả dụng không được lớn hơn tổng số bản.";

        return null;
    }

    private static Book CloneBook(Book source) => new()
    {
        Id = source.Id,
        Code = source.Code,
        Title = source.Title,
        Author = source.Author,
        Category = source.Category,
        TotalCopies = source.TotalCopies,
        AvailableCopies = source.AvailableCopies
    };

    private void RaiseCommandStates()
    {
        LoadCommand.RaiseCanExecuteChanged();
        NewCommand.RaiseCanExecuteChanged();
        SaveCommand.RaiseCanExecuteChanged();
        DeleteCommand.RaiseCanExecuteChanged();
    }
}