using System;

namespace classtask;


public class Chicken : Bird
{
    public Chicken(string name) : base(name)
    {
    }

    public override void Sound()
    {
        System.Console.WriteLine("qut qut qut");
    }

    public override void Walk()
    {
        System.Console.WriteLine("chicken walks");
    }
}
