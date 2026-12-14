int firstNumber = 10;
int secondNumber = firstNumber;
secondNumber = 20;

Console.WriteLine($"firstNumber: {firstNumber}");
Console.WriteLine($"secondNumber: {secondNumber}");

var firstPerson = new Person("Aarav");
var secondPerson = firstPerson;
secondPerson.Name = "Maya";

Console.WriteLine($"firstPerson: {firstPerson.Name}");
Console.WriteLine($"secondPerson: {secondPerson.Name}");

public sealed class Person(string name)
{
    public string Name { get; set; } = name;
}
