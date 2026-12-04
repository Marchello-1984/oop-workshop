using LibraryApp.Domain;

namespace LibraryApp.Presentation;

public class StaffMenu{
    private readonly Library _library;
    private readonly bool _isAdmin;

    public StaffMenu(Library library, Employee staff){
        _library = library;
        _isAdmin = staff is Admin;
    }

    public void Run(){
        bool running = true;
        while (running){
            Console.WriteLine();
            Console.WriteLine(_isAdmin ? "--- Admin menu ---" : "--- Employee menu ---");
            Console.WriteLine("1. List items");
            Console.WriteLine("2. Add an item");
            Console.WriteLine("3. Remove an item");
            if (_isAdmin){
                Console.WriteLine("4. List users");
                Console.WriteLine("5. Add a user");
                Console.WriteLine("6. Remove a user");
                Console.WriteLine("7. Rename a user");
            }
            Console.WriteLine("0. Exit");

            int max = _isAdmin ? 7 : 3;
            int choice = ConsoleHelper.ReadInt("Choose: ", 0, max);

            try{
                switch (choice){
                    case 1: ConsoleHelper.PrintMedia(_library.SortByTitle()); break;
                    case 2: AddItem(); break;
                    case 3: RemoveItem(); break;
                    case 4: ConsoleHelper.PrintUsers(_library.Users); break;
                    case 5: AddUser(); break;
                    case 6: RemoveUser(); break;
                    case 7: RenameUser(); break;
                    case 0: running = false; break;
                    }
                }catch (LibraryException ex){
                    Console.WriteLine("Error: " + ex.Message);
            }
        }
    }

    private void AddItem(){
        Console.WriteLine("1. E-book  2. Movie  3. Song  4. Video game  5. App  6. Podcast  7. Image");
        int type = ConsoleHelper.ReadInt("Type: ", 1, 7);
        string title = ConsoleHelper.ReadText("Title: ");

        Media item;
        switch (type){
            case 1: item = new EBook(title, "Unknown", 0); break;
            case 2: item = new Movie(title, "Unknown", 0); break;
            case 3: item = new Song(title, "Unknown", 0); break;
            case 4: item = new VideoGame(title, "Unknown", 0); break;
            case 5: item = new App(title, "Unknown", "1.0"); break;
            case 6: item = new Podcast(title, "Unknown", 1); break;
            case 7: item = new Image(title, "jpg", 0); break;
            default: throw new LibraryException("Unknown type.");
        }

        _library.AddMedia(item);
        Console.WriteLine($"Added '{item.Title}'.");
    }

    private void RemoveItem(){
        Media item = ConsoleHelper.PickMedia(_library.Items);
        _library.RemoveMedia(item);
        Console.WriteLine($"Removed '{item.Title}'.");
    }

    private void AddUser(){
        Console.WriteLine("1. Borrower  2. Employee");
        int role = ConsoleHelper.ReadInt("Role: ", 1, 2);
        string name = ConsoleHelper.ReadText("Name: ");
        int age = ConsoleHelper.ReadInt("Age: ", 0, 120);
        string ssn = ConsoleHelper.ReadText("Social security number: ");

        User user;
        if (role == 1){
            user = new Borrower(name, age, ssn);
        }else{
            user = new Employee(name, age, ssn);
        }

        _library.AddUser(user);
        Console.WriteLine($"Added {user.Role} {user.Name}.");
    }

    private void RemoveUser(){
        User user = ConsoleHelper.PickUser(_library.Users);
        _library.RemoveUser(user);
        Console.WriteLine($"Removed {user.Name}.");
    }

    private void RenameUser(){
        User user = ConsoleHelper.PickUser(_library.Users);
        user.Name = ConsoleHelper.ReadText("New name: ");
        Console.WriteLine($"User is now called {user.Name}.");
    }
}
