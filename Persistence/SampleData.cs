using LibraryApp.Domain;

namespace LibraryApp.Persistence;

public static class SampleData{
    public static Library Create(){
        Library library = new Library();

        library.AddMedia(new EBook("Clean Code", "Robert Martin", 464));
        library.AddMedia(new Movie("Inception", "Christopher Nolan", 148));
        library.AddMedia(new Song("Thriller", "Michael Jackson", 5));
        library.AddMedia(new VideoGame("Zelda", "Nintendo", 2017));
        library.AddMedia(new App("Calculator", "Acme", "1.0"));
        library.AddMedia(new Podcast("Tech Talk", "Sam", 12));
        library.AddMedia(new Image("Sunset", "jpg", 2048));

        library.AddUser(new Borrower("Anna", 25, "111111-1111"));
        library.AddUser(new Borrower("Ben", 30, "444444-4444"));
        library.AddUser(new Employee("Erik", 40, "222222-2222"));
        library.AddUser(new Admin("Alice", 50, "333333-3333"));

        return library;
    }
}
