namespace LibraryApp.Domain;

public class Admin : Employee{
    public Admin(string name, int age, string ssn) : base(name, age, ssn) { }

    public override string Role => "Admin";
}
