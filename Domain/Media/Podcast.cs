namespace LibraryApp.Domain;

public class Podcast : Media, IDownloadable, IUsable, ICompletable{
    public string Host { get; }
    public int EpisodeNumber { get; }

    public Podcast(string title, string host, int episodeNumber) : base(title){
        Host = host;
        EpisodeNumber = episodeNumber;
    }

    public override string TypeName => "Podcast";
    public override string Details() => $"{Title}, episode {EpisodeNumber}, hosted by {Host}";

    public string Download() => $"Downloading podcast '{Title}'...";
    public string UseName => "Listen";
    public string Use() => $"Listening to '{Title}'...";
    public string Complete() => $"You finished episode {EpisodeNumber} of '{Title}'!";
}
