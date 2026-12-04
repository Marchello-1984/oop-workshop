using LibraryApp.Domain;

namespace LibraryApp.Presentation;

public static class ConsoleHelper{
    public static string ReadText(string prompt){
        while (true){
            Console.Write(prompt);
            string? line = Console.ReadLine();

            if (line == null){                
                throw new EndOfStreamException();
            }
            if (!string.IsNullOrWhiteSpace(line)){
                return line.Trim();
            }

            Console.WriteLine("Input cannot be empty. Try again.");
        }
    }

    public static int ReadInt(string prompt, int min, int max){
        while (true){
            string text = ReadText(prompt);
            if (int.TryParse(text, out int number) && number >= min && number <= max){
                return number;
            }

            Console.WriteLine($"Please enter a whole number between {min} and {max}.");
        }
    }

    public static void PrintMedia(IReadOnlyList<Media> list){
        if (list.Count == 0){
            Console.WriteLine("(nothing to show)");
            return;
        }

        for (int i = 0; i < list.Count; i++){
            Media m = list[i];
            Console.WriteLine($"{i + 1}. [{m.TypeName}] {m.Title} - {m.Status()} - rating {m.AverageRating:0.0} ({m.RatingCount})");
        }
    }

    public static Media PickMedia(IReadOnlyList<Media> list){
        if (list.Count == 0){
            throw new LibraryException("There are no items.");
        }

        PrintMedia(list);
        int number = ReadInt("Item number: ", 1, list.Count);
        return list[number - 1];
    }

    public static void PrintUsers(IReadOnlyList<User> list){
        if (list.Count == 0){
            Console.WriteLine("(nobody to show)");
            return;
        }

        for (int i = 0; i < list.Count; i++){
            User u = list[i];
            Console.WriteLine($"{i + 1}. [{u.Role}] {u.Name}, age {u.Age}, ssn {u.Ssn}");
        }
    }

    public static User PickUser(IReadOnlyList<User> list){
        if (list.Count == 0){
            throw new LibraryException("There are no users.");
        }

        PrintUsers(list);
        int number = ReadInt("User number: ", 1, list.Count);
        return list[number - 1];
    }
}
