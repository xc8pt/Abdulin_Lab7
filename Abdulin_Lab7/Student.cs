//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

//namespace Abdulin_Lab7
//{
//    internal class Student
//    {
//        static void Main(string[] args)
//        {
//            Student misha = new Student();
//            misha.name = "Миша косолапый";
//            misha.age = 42;
//            misha.group = "Groupa Krovi";
//            misha.PrintInfo();
//            Console.WriteLine($"Студент {misha.name} совершенолетний - {misha.IsAdult()}");
//        }
//    }
class Student
{
    public string name;
    public int age;
    public string group;

    public Student()
    {
        Console.WriteLine("Создание объекта Студент");
        name = "Rinat";
        age = 18;
        group = "ISP-233";

    }
    public void PrintInfo()
    {
        Console.WriteLine($" Имя: {name}, возраст: {age}, группа: {group}");

    }
}

