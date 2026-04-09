using System;
using System.Resources;
using System.Runtime.InteropServices.Marshalling;
using System.Collections.Generic;
public class Program
{
    public static void Main(string[] args)
    {

        List<Spacecraft> list = new List<Spacecraft>();
        list.Add(new Rocket("Vistok", 100));
        list.Add(new Shuttle("Columbia", 80));
        list.Add(new Satellite("Hubble", 50));

        foreach (Spacecraft i in list)
        {
            i.Launch();
            i.Status();
        }

        list[0].CalculateTrajectory(100);
        list[0].CalculateTrajectory(100, 45);

        list[1].CalculateTrajectory(80);
        list[1].CalculateTrajectory(80, 20);

        list[2].CalculateTrajectory(50);
        list[2].CalculateTrajectory(50, 20);

        object obj = new Coordinates(1, 4, 9);

        Coordinates c = (Coordinates)obj;
        c.DisplayInfo();

    }
}

public abstract class Spacecraft
{
    protected string Name;
    protected int FuelLevel;
    public Spacecraft(string name, int fuelLevel)
    {
        this.Name = name;
        this.FuelLevel = fuelLevel;

    }


    public abstract void Launch();
    public virtual void Status()
    {
        Console.WriteLine("wait for the information");
    }


    public void CalculateTrajectory(int speed)
    {
        Console.WriteLine($"{Name}'s trajectory in speed is {speed}");
    }

    public void CalculateTrajectory(int speed, int angle)
    {
        Console.WriteLine($"{Name}'s trajectory in speed is {speed} and in angle is {angle}");
    }
}

public class Rocket : Spacecraft, IFuelConsumer
{
    public Rocket(string name, int fuelLevel) : base(name, fuelLevel)
    {

    }

    public override void Launch()
    {
        Console.WriteLine($"{Name} is launched vertically in the space");
    }

    public override void Status()
    {
        Console.WriteLine($"{Name} is getting ready for the launch with this amount of {FuelLevel} fuel");
    }
    public void ConsumeFuel(double amount)
    {
        FuelLevel -= (int)amount;
        Console.WriteLine($"{Name} used {amount} amount of fuel and have {FuelLevel} now");
    }

}
public class Shuttle : Spacecraft, IFuelConsumer
{
    public Shuttle(string Name, int FuelLevel) : base(Name, FuelLevel)
    {

    }

    public override void Launch()
    {
        Console.WriteLine($"{Name} is launching with austronauts");
    }

    public override void Status()
    {
        Console.WriteLine($"{Name} is getting ready for launch with {FuelLevel} fuel");
    }
    public void ConsumeFuel(double amount)
    {
        FuelLevel -= (int)amount;
        Console.WriteLine($"{Name} just used {amount} amount of fuel and have {FuelLevel} now");
    }


}

public class Satellite : Spacecraft, IFuelConsumer
{
    public Satellite(string Name, int FuelLevel) : base(Name, FuelLevel)
    {

    }

    public override void Launch()
    {
        Console.WriteLine($"{Name} launchhed succesful");

    }

    public override void Status()
    {
        Console.WriteLine($"{Name} is getting ready for launch with this {FuelLevel} fuel");
    }

    public void ConsumeFuel(double amount)
    {
        FuelLevel -= (int)amount;
        Console.WriteLine($"{Name} used {amount} amount of fuel and have {FuelLevel} fuel now");
    }
}

public interface IFuelConsumer
{
    void ConsumeFuel(double amount);

}

public struct Coordinates
{
    public double X;
    public double Y;
    public double Z;

    public Coordinates(double x, double y, double z)
    {
        this.X = x;
        this.Y = y;
        this.Z = z;
    }

    public void DisplayInfo()
    {
        Console.WriteLine($"its coordinates are {X}, {Y}, {Z} ");
    }

}




public record Mission
{
    public string Name { get; set; }
    public string Destination { get; set; }
    public int Duration { get; set; }

}


