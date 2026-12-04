namespace LibraryApp.Domain;

public class App : Media, IDownloadable, IUsable{
    public string Publisher { get; }
    public string Version { get; }

    public App(string title, string publisher, string version) : base(title){
        Publisher = publisher;
        Version = version;
    }

    public override string TypeName => "App";
    public override string Details() => $"{Title} v{Version} by {Publisher}";

    public string Download() => $"Downloading app '{Title}'...";
    public string UseName => "Execute";
    public string Use() => $"Running '{Title}'...";
}
