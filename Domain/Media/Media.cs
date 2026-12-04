namespace LibraryApp.Domain;

public abstract class Media{
    private readonly List<int> _ratings = new List<int>();
    private readonly List<Borrower> _everBorrowedBy = new List<Borrower>();

    public string Title { get; }
    public Borrower? BorrowedBy { get; private set; }   
    public DateTime? DueDate { get; private set; }      

    public bool IsBorrowed => BorrowedBy != null;
    public int RatingCount => _ratings.Count;
    public double AverageRating => _ratings.Count == 0 ? 0 : _ratings.Average();

    public abstract string TypeName { get; }
    public abstract string Details();

    protected Media(string title){
        if (string.IsNullOrWhiteSpace(title)){
            throw new LibraryException("Title cannot be empty.");
        }
        Title = title.Trim();
    }

    public string Status(){
        if (IsBorrowed){
            return $"borrowed, due {DueDate:yyyy-MM-dd}";
        }
        return "available";
    }

    public void Borrow(Borrower borrower){
        if (IsBorrowed){
            throw new LibraryException($"'{Title}' is already borrowed.");
        }

        BorrowedBy = borrower;
        DueDate = DateTime.Today.AddDays(14);

        if (!_everBorrowedBy.Contains(borrower)){
            _everBorrowedBy.Add(borrower);
        }
    }

    public void Return(Borrower borrower){
        if (!IsBorrowed){
            throw new LibraryException($"'{Title}' has not been borrowed, so it cannot be returned.");
        }
        if (BorrowedBy != borrower){
            throw new LibraryException($"'{Title}' is borrowed by someone else.");
        }

        BorrowedBy = null;
        DueDate = null;
    }

    public void Rate(Borrower borrower, int stars){
        if (!_everBorrowedBy.Contains(borrower)){
            throw new LibraryException("You can only rate items you have borrowed.");
        }
        if (stars < 1 || stars > 5){
            throw new LibraryException("A rating must be between 1 and 5.");
        }

        _ratings.Add(stars);
    }

    public void EnsureBorrowedBy(Borrower borrower){
        if (BorrowedBy != borrower){
            throw new LibraryException($"You must borrow '{Title}' first.");
        }
    }
}
