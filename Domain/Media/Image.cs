namespace LibraryApp.Domain;

public class Image : Media, IDownloadable, IUsable{
    public string FileFormat { get; }
    public int SizeKb { get; }

    public Image(string title, string fileFormat, int sizeKb) : base(title){
        FileFormat = fileFormat;
        SizeKb = sizeKb;
    }

    public override string TypeName => "Image";
    public override string Details() => $"{Title}.{FileFormat}, {SizeKb} KB";

    public string Download() => $"Downloading image '{Title}'...";
    public string UseName => "Display";
    public string Use() => $"Displaying '{Title}'...";
}
