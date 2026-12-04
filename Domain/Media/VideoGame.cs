namespace LibraryApp.Domain;

public class VideoGame : Media, IDownloadable, IUsable, ICompletable{
    public string Publisher { get; }
    public int Year { get; }

    public VideoGame(string title, string publisher, int year) : base(title){
        Publisher = publisher;
        Year = year;
    }

    public override string TypeName => "Video game";
    public override string Details() => $"{Title} by {Publisher}, {Year}";

    public string Download() => $"Downloading game '{Title}'...";
    public string UseName => "Play";
    public string Use() => $"Playing '{Title}'...";
    public string Complete() => $"You completed '{Title}'!";
}
