using System;

class Character
{
    public int Health;
    public int Mana;
    public string Name;

    public Character(string name, int health, int mana)
    {
        this.Name = name;
        this.Health = health;
        this.Mana = mana;
    }

    public void Attack()
    {
        Console.WriteLine($"{this.Name} атакует!");
    }
}

class Program
{
    static void Main()
    {
        Character warrior = new Character("Воин", 100, 20);
        Character mage = new Character("Маг", 60, 120);
        Character archer = new Character("Лучник", 80, 50);

        warrior.Attack(); 
        mage.Attack();    
        archer.Attack();  

        Console.WriteLine($"Воин: здоровье = {warrior.Health}, мана = {warrior.Mana}");
        Console.WriteLine($"Маг: здоровье = {mage.Health}, мана = {mage.Mana}");
        Console.WriteLine($"Лучник: здоровье = {archer.Health}, мана = {archer.Mana}");
    }
}
