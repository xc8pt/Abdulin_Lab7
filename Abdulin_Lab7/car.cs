class car
{
    public string model;
    private int currentSpeed;
    protected string? engineType;

    public void Accelerate(int speed)
    {
        if (speed > 0)
        {
            currentSpeed += speed;
            Console.WriteLine($"Разгон до {currentSpeed} км/ч");
        }
    }
    private void CheckEngine()
    {
        Console.WriteLine("Проверка двигателя...");
    }
    protected void SetEngine(string type)
    {
        engineType = type;
    }
    
    
}

