using System;



public abstract class Bird
{
    public string Name { get; set; } = "";

    public Bird()
    {
        
    }

    public Bird(string name)
    {
        Name = name;
    }

    public abstract void Sound();
    public abstract void Walk();
    public virtual void Eat()
    {
        System.Console.WriteLine("eating food");
    }
}
