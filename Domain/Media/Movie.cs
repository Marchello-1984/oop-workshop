namespace LibraryApp.Domain;

public class Movie : Media, IDownloadable, IUsable{
    public string Director { get; }
    public int Minutes { get; }

    public Movie(string title, string director, int minutes) : base(title){
        Director = director;
        Minutes = minutes;
    }

    public override string TypeName => "Movie";
    public override string Details() => $"{Title} directed by {Director}, {Minutes} min";

    public string Download() => $"Downloading movie '{Title}'...";
    public string UseName => "Watch";
    public string Use() => $"Watching '{Title}'...";
}
