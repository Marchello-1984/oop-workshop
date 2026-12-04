using LibraryApp.Domain;

namespace LibraryApp.Presentation;

public class BorrowerMenu{
    private readonly Library _library;
    private readonly Borrower _borrower;

    public BorrowerMenu(Library library, Borrower borrower){
        _library = library;
        _borrower = borrower;
    }

    public void Run(){
        bool running = true;
        while (running){
            Console.WriteLine();
            Console.WriteLine($"--- Borrower menu ({_borrower.Name}) ---");
            Console.WriteLine("1. List items");
            Console.WriteLine("2. Show details of an item");
            Console.WriteLine("3. Borrow an item");
            Console.WriteLine("4. Return an item");
            Console.WriteLine("5. Rate an item");
            Console.WriteLine("6. Use an item (read/watch/play/...)");
            Console.WriteLine("7. Download an item");
            Console.WriteLine("8. Complete an item (games and podcasts)");
            Console.WriteLine("0. Exit");

            int choice = ConsoleHelper.ReadInt("Choose: ", 0, 8);

            try{
                switch (choice){
                    case 1: ListItems(); break;
                    case 2: ShowDetails(); break;
                    case 3: Borrow(); break;
                    case 4: Return(); break;
                    case 5: Rate(); break;
                    case 6: Use(); break;
                    case 7: Download(); break;
                    case 8: Complete(); break;
                    case 0: running = false; break;
                }
            }catch (LibraryException ex){
                Console.WriteLine("Error: " + ex.Message);
            }
        }
    }

    private void ListItems(){
        List<string> types = _library.Items.Select(item => item.TypeName).Distinct().ToList();

        Console.WriteLine("0. All items (sorted by title)");
        for (int i = 0; i < types.Count; i++){
            Console.WriteLine($"{i + 1}. {types[i]}");
        }

        int choice = ConsoleHelper.ReadInt("Which? ", 0, types.Count);

        if (choice == 0){
            ConsoleHelper.PrintMedia(_library.SortByTitle());
        }else{
            ConsoleHelper.PrintMedia(_library.GetByType(types[choice - 1]));
        }
    }

    private void ShowDetails(){
        Media item = ConsoleHelper.PickMedia(_library.Items);
        Console.WriteLine(item.Details());
    }

    private void Borrow(){
        Media item = ConsoleHelper.PickMedia(_library.Items);
        item.Borrow(_borrower);
        Console.WriteLine($"You borrowed '{item.Title}'. Please return it by {item.DueDate:yyyy-MM-dd}.");
    }

    private void Return(){
        Media item = ConsoleHelper.PickMedia(_library.Items);
        item.Return(_borrower);
        Console.WriteLine($"You returned '{item.Title}'. Thank you!");
    }

    private void Rate(){
        Media item = ConsoleHelper.PickMedia(_library.Items);
        int stars = ConsoleHelper.ReadInt("Stars (1-5): ", 1, 5);
        item.Rate(_borrower, stars);
        Console.WriteLine("Thanks for rating!");
    }

    private void Use(){
        Media item = ConsoleHelper.PickMedia(_library.Items);
        item.EnsureBorrowedBy(_borrower);

        if (item is IUsable usable){
            Console.WriteLine(usable.Use());
        }else{
            Console.WriteLine("This item cannot be used.");
        }
    }

    private void Download(){
        Media item = ConsoleHelper.PickMedia(_library.Items);
        item.EnsureBorrowedBy(_borrower);

        if (item is IDownloadable downloadable){
            Console.WriteLine(downloadable.Download());
        }else{
            Console.WriteLine("This item cannot be downloaded.");
        }
    }

    private void Complete(){
        Media item = ConsoleHelper.PickMedia(_library.Items);
        item.EnsureBorrowedBy(_borrower);

        if (item is ICompletable completable){
            Console.WriteLine(completable.Complete());
        }else{
            Console.WriteLine("This item cannot be completed.");
        }
    }
}
