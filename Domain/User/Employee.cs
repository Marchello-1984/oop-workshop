namespace LibraryApp.Domain;

public class Employee : User{
    public Employee(string name, int age, string ssn) : base(name, age, ssn) { }

    public override string Role => "Employee";
}
