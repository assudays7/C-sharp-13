using System;

namespace classtask;


public class Eagle : Bird
{
    public Eagle(string name) : base(name)
    {
    }

    public override void Sound()
    {
        System.Console.WriteLine("some sound");
    }

    public override void Walk()
    {
        System.Console.WriteLine("Eagle walks");
    }

    public void Fly()
    {
        System.Console.WriteLine("The eagle flying");
    }
}
