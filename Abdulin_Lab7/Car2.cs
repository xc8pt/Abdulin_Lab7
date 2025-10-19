//using System;

//class Car2
//{
//    public string Model;
//    public int Speed;
//    public int MaxSpeed;

//    public Car2(string model, int maxSpeed)
//    {
//        this.Model = model;
//        this.Speed = 0;
//        this.MaxSpeed = maxSpeed;
//    }

//    public void Accelerate(int delta)
//    {
//        this.Speed += delta;
//        if (this.Speed > this.MaxSpeed)
//        {
//            this.Speed = this.MaxSpeed;
//        }
//    }

//    public void Brake()
//    {
//        this.Speed = 0;
//    }

//    public void PrintInfo()
//    {
//        Console.WriteLine($"Модель: {this.Model}, Текущая скорость: {this.Speed} км/ч");
//    }
//}

//class Program
//{
//    static void Main()
//    {
//        Car2 car = new Car2("Tesla Model S", 250);
//        car.Accelerate(220);
//        car.PrintInfo(); 
//        car.Brake();
//        Console.WriteLine($"После торможения: {car.Speed} км/ч"); 
//    }
//}
