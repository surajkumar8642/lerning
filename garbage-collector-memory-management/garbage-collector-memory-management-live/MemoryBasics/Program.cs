using System.Runtime.CompilerServices;

Console.WriteLine("Hello, World!");


int fastval = 10;
int secondVal = fastval;
secondVal = 20;
fastval = 30;

Console.WriteLine(fastval);
Console.WriteLine(secondVal);

var fastperson = new person("Arav");

var secondperson = fastperson;

secondperson.name = "maya";


Console.WriteLine(secondperson.name);
Console.WriteLine(fastperson.name);







public  class person(string name ) 
{
    public string name { get; set; } = name;

  
}