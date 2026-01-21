using System;

class Student
{
    public string Name;
    public int Age;

    public void Show()
    {
        Console.WriteLine("name: " + Name);
        Console.WriteLine("age: " + Age);
    }
}

class Program
{
    static void Main()
    {
        Student s1 = new Student();

        s1.Name = "Ali";
        s1.Age = 20;

        s1.Show();
    }
}
