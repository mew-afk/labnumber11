class Animal {
    public string food = "еда";
    public string location = "место";
    public virtual void makeNoise()
    {
        Console.WriteLine("");
    }
    public virtual void eat()
    {
        Console.WriteLine("");
    }
    public virtual void sleep()
    {
        Console.WriteLine("");
    }
}
class Dog : Animal
{
    public Dog(string food, string location)
    {
        base.food = "кость";
        base.location = "будка";
        string command = "Дай лапу";
    }
    public override void makeNoise()
    {
        Console.WriteLine("bark-bark");
    }
    public override void eat()
    {
        Console.WriteLine("Собака кушает кость");
    }
    public virtual void sleep()
    {
        Console.WriteLine("Собака спит");
    }
}
class Cat : Animal
{
    public Cat(string food, string location)
    {
        base.food = "рыба";
        base.location = "диван";
        string disire = "Я хочу нагадить тебе в тапки";
    }
    public override void makeNoise()
    {
        Console.WriteLine("mew-mew");
    }
    public override void eat()
    {
        Console.WriteLine("Кот кушает рыбу");
    }
    public virtual void sleep()
    {
        Console.WriteLine("Кот спит");
    }
}
class Horse : Animal
{
    public Horse(string food, string location)
    {
        base.food = "кость";
        base.location = "будка";
        string ride = "ride a horse, save a cowdoy";
    }
    public override void makeNoise()
    {
        Console.WriteLine("igogo");
    }
    public override void eat()
    {
        Console.WriteLine("Лошадь кушает траву");
    }
    public virtual void sleep()
    {
        Console.WriteLine("Лошадь спит");
    }
}
class Veterinar
{
    public void treatAnimal(Animal animal)
    {
        Console.WriteLine($"Еда для этого животного {animal.food}");
        Console.WriteLine($"Место для этого животного {animal.location}");
    }
}