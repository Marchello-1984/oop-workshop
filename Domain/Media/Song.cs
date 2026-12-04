namespace LibraryApp.Domain;

public class Song : Media, IDownloadable, IUsable{
    public string Singer { get; }
    public int Minutes { get; }

    public Song(string title, string singer, int minutes) : base(title){
        Singer = singer;
        Minutes = minutes;
    }

    public override string TypeName => "Song";
    public override string Details() => $"{Title} sung by {Singer}, {Minutes} min";

    public string Download() => $"Downloading song '{Title}'...";
    public string UseName => "Play";
    public string Use() => $"Playing '{Title}'...";
}
