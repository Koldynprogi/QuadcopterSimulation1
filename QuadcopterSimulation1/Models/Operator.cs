using System;
using System.Collections.Generic;

namespace QuadcopterSimulation1.Models
{
    public class Operator
    {
        public string Name { get; set; }
        public List<Quadcopter> Quadcopters { get; } = new List<Quadcopter>();

        public event Action<string> OnMessage;

        public Operator(string name)
        {
            Name = name;
        }

        public void AddQuadcopter(Quadcopter quad)
        {
            Quadcopters.Add(quad);
            quad.OnStatusChanged += (msg) => OnMessage?.Invoke(msg);
        }

        public void StartAll()
        {
            OnMessage?.Invoke($"{Name} включает пульт управления...");
            foreach (var quad in Quadcopters)
            {
                quad.StartFlight();
            }
        }
    }
}
