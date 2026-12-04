namespace LibraryApp.Domain;

public abstract class User{
    private string _name = "";

    public string Name{
        get { return _name; }
        set
        {
            if (string.IsNullOrWhiteSpace(value)){
                throw new LibraryException("Name cannot be empty.");
            }
            _name = value.Trim();
        }
    }

    public int Age { get; }
    public string Ssn { get; }

    public abstract string Role { get; }

    protected User(string name, int age, string ssn){
        if (age < 0 || age > 120){
            throw new LibraryException("Age must be between 0 and 120.");
        }
        if (string.IsNullOrWhiteSpace(ssn)){
            throw new LibraryException("Social security number cannot be empty.");
        }

        Name = name; 
        Age = age;
        Ssn = ssn.Trim();
    }
}
