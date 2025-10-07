using System;
using System.Threading;

namespace QuadcopterSimulation1.Models
{
    public class Mechanic : IMechanic
    {
        public void Repair(Quadcopter quadcopter)
        {
            Console.WriteLine($"Механик чинит квадрокоптер {quadcopter.Name}...");
            Thread.Sleep(2000);
            quadcopter.IsBroken = false;
            Console.WriteLine($"Квадрокоптер {quadcopter.Name} починен!");
        }
    }
}
