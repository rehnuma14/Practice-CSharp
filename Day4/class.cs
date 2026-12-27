using System.ComponentModel.DataAnnotations;
using System.Dynamic;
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






class Student : Person
{
    public int ID{get; set;}

    public Student() : base()
    {
    }

    public Student(string name, int age, int id): base(name, age)
    {
        Name=name;
        Age= age;
        ID=id;
    }

    public Student (Student s): base()
    {
        ID=s.ID;
    }

    public void display()
    {
        Console.WriteLine("Name:" + Name + ", Age:" + Age + ", ID:" + ID);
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


    Student s1=new Student();

    Student s2=new Student("Bob",22,1123);

    Student s3=new Student(s2);


    s1.display();
    s2.display();
    s3.display();


}
}
