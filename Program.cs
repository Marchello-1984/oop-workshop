using LibraryApp.Domain;
using LibraryApp.Persistence;
using LibraryApp.Presentation;

namespace LibraryApp;

public class Program{
    public static void Main(string[] args){
        try{
            if (args.Length > 0 && args[0] == "check"){
                SelfCheck.Run();
                return;
            }

            Library library = SampleData.Create();

            Console.WriteLine("Welcome to Sonderborg Library!");
            Console.WriteLine("1. Borrower");
            Console.WriteLine("2. Employee");
            Console.WriteLine("3. Admin");
            int choice = ConsoleHelper.ReadInt("I am a: ", 1, 3);

            string role;
            if (choice == 1) role = "Borrower";
            else if (choice == 2) role = "Employee";
            else role = "Admin";

            Console.WriteLine("Who are you?");
            User user = ConsoleHelper.PickUser(library.GetUsersByRole(role));

            if (user is Borrower borrower){
                new BorrowerMenu(library, borrower).Run();
            }else if (user is Employee staff){     
                new StaffMenu(library, staff).Run();
            }

            Console.WriteLine("Goodbye!");
        }catch (EndOfStreamException){
            Console.WriteLine();
            Console.WriteLine("Input ended. Goodbye!");
        }
    }
}
