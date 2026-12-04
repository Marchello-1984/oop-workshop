namespace LibraryApp.Domain;

public class EBook : Media, IDownloadable, IUsable{
    public string Author { get; }
    public int Pages { get; }

    public EBook(string title, string author, int pages) : base(title){
        Author = author;
        Pages = pages;
    }

    public override string TypeName => "E-book";
    public override string Details() => $"{Title} by {Author}, {Pages} pages";

    public string Download() => $"Downloading e-book '{Title}'...";
    public string UseName => "Read";
    public string Use() => $"Reading '{Title}'...";
}
