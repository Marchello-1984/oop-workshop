namespace LibraryApp.Domain;

public class Borrower : User{
    public Borrower(string name, int age, string ssn) : base(name, age, ssn) { }

    public override string Role => "Borrower";
}
