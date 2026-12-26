using System.ComponentModel.DataAnnotations;
using System.Security.Cryptography.X509Certificates;

class Person
{
    public string Name{get;set;}
    public int Age{get;set;}

    public Person ()
    {
        Name="unknown";
        Age=0;
    }

    public Person (string name, int age)
    {
        Name=name;
        Age=age;
    }

    public Person (Person p)
    {
        Name=p.Name;
        Age=p.Age;
    }

    public void display()
    {
        Console.WriteLine("Name:"+Name+" ,Age:"+Age);
    }
}


class Prog
{
   static void Main()
{
    Person p1 = new Person();

    Person p2 = new Person("Rehnuma", 22);

    Person p3 = new Person(p2);

    p1.display();
    p2.display();
    p3.display();
}
}