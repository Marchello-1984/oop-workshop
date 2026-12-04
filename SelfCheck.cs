using LibraryApp.Domain;
using LibraryApp.Persistence;

namespace LibraryApp;

public static class SelfCheck
{
    private static int _failed = 0;

    public static void Run(){
        Library lib = SampleData.Create();
        Borrower anna = new Borrower("Test Anna", 25, "T1");
        Borrower ben = new Borrower("Test Ben", 30, "T2");
        Media book = new EBook("Test Book", "Author", 100);
        lib.AddMedia(book);
        lib.AddUser(anna);
        lib.AddUser(ben);

        Console.WriteLine("--- Borrow / return ---");
        ExpectError("Cannot return a book that was never borrowed", () => book.Return(anna));
        ExpectError("Cannot rate before borrowing", () => book.Rate(anna, 5));
        ExpectError("Cannot read before borrowing", () => book.EnsureBorrowedBy(anna));
        Expect("Anna can borrow an available book", () =>{
            book.Borrow(anna);
            return book.IsBorrowed && book.BorrowedBy == anna;
        });
        Expect("Due date is 14 days from today", () => book.DueDate == DateTime.Today.AddDays(14));
        ExpectError("Ben cannot borrow a book that is already borrowed", () => book.Borrow(ben));
        ExpectError("Ben cannot return a book Anna borrowed", () => book.Return(ben));
        ExpectError("Ben cannot read a book Anna borrowed", () => book.EnsureBorrowedBy(ben));
        Expect("Anna can read the book she borrowed", () =>{
            book.EnsureBorrowedBy(anna);
            return book is IUsable;
        });

        Console.WriteLine("--- Rating ---");
        ExpectError("Rating 0 is rejected", () => book.Rate(anna, 0));
        ExpectError("Rating 6 is rejected", () => book.Rate(anna, 6));
        Expect("Anna can rate with 5", () =>{
            book.Rate(anna, 5);
            return book.AverageRating == 5 && book.RatingCount == 1;
        });
        ExpectError("Ben has not borrowed it, so he cannot rate", () => book.Rate(ben, 1));

        Console.WriteLine("--- Return again ---");
        ExpectError("Cannot remove an item that is borrowed", () => lib.RemoveMedia(book));
        ExpectError("Cannot remove a user who has borrowed items", () => lib.RemoveUser(anna));
        Expect("Anna can return her book", () =>{
            book.Return(anna);
            return !book.IsBorrowed && book.BorrowedBy == null && book.DueDate == null;
        });
        ExpectError("Cannot return the same book twice", () => book.Return(anna));
        Expect("Anna can still rate after returning (she borrowed it before)", () =>{
            book.Rate(anna, 3);
            return book.AverageRating == 4;
        });
        Expect("Ben can borrow it now that it is back", () =>{
            book.Borrow(ben);
            return book.BorrowedBy == ben;
        });

        Console.WriteLine("--- Library ---");
        Expect("Ben returns it, then it can be removed", () =>{
            book.Return(ben);
            lib.RemoveMedia(book);
            return !lib.Items.Contains(book);
        });
        ExpectError("Cannot remove the same item twice", () => lib.RemoveMedia(book));
        Expect("GetByType finds exactly one Movie", () => lib.GetByType("Movie").Count == 1);
        Expect("SortByTitle puts 'Calculator' first", () => lib.SortByTitle()[0].Title == "Calculator");
        Expect("Removing a user without items works", () =>{
            lib.RemoveUser(ben);
            return !lib.Users.Contains(ben);
        });

        Console.WriteLine("--- Validation ---");
        ExpectError("Empty title is rejected", () => new Movie("  ", "X", 1));
        ExpectError("Empty user name is rejected", () => new Borrower("", 20, "X1"));
        ExpectError("Negative age is rejected", () => new Borrower("Bob", -1, "X2"));
        ExpectError("Age 200 is rejected", () => new Borrower("Bob", 200, "X3"));
        ExpectError("Empty social security number is rejected", () => new Borrower("Bob", 20, ""));
        ExpectError("Duplicate social security number is rejected", () => lib.AddUser(new Borrower("Copy", 20, "T1")));

        Console.WriteLine("--- Abilities and roles ---");
        Expect("VideoGame can be completed", () => new VideoGame("G", "P", 2020) is ICompletable);
        Expect("Podcast can be completed", () => new Podcast("P", "H", 1) is ICompletable);
        Expect("EBook cannot be completed", () => !(new EBook("B", "A", 1) is ICompletable));
        Expect("Movie can be downloaded and used", () =>{
            Media m = new Movie("M", "D", 90);
            return m is IDownloadable && m is IUsable;
        });
        Expect("An Admin is an Employee", () => new Admin("A", 40, "X4") is Employee);

        Console.WriteLine();
        if (_failed == 0){
            Console.WriteLine("All checks passed.");
        }else{
            Console.WriteLine($"{_failed} check(s) FAILED.");
        }
    }

    private static void Expect(string name, Func<bool> test){
        Print(name, test());
    }

    private static void ExpectError(string name, Action action){
        bool threw = false;
        try{
            action();
        }catch (LibraryException){
            threw = true;
        }
        Print(name, threw);
    }

    private static void Print(string name, bool ok){
        if (!ok){
            _failed++;
        }
        Console.WriteLine((ok ? "PASS  " : "FAIL  ") + name);
    }
}
