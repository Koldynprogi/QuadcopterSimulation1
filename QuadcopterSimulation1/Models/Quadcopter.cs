using System;
using System.Threading;
using System.Threading.Tasks;

namespace QuadcopterSimulation1.Models
{
    public class Quadcopter
    {
        public string Name { get; set; }
        public bool IsFlying { get; private set; }
        public bool IsBroken { get; set; }
        public bool GpsEnabled { get; private set; } = true;

        public event Action<string> OnStatusChanged;
        public event Action<Quadcopter> OnCrashed;

        private Random random = new Random();

        public Quadcopter(string name)
        {
            Name = name;
        }

        public async void StartFlight()
        {
            if (IsBroken)
            {
                OnStatusChanged?.Invoke($"{Name}: не может лететь — поломка!");
                return;
            }

            IsFlying = true;
            OnStatusChanged?.Invoke($"{Name}: взлетел!");

            await Task.Run(() =>
            {
                for (int i = 0; i < 10; i++)
                {
                    Thread.Sleep(500);

                    if (random.NextDouble() < 0.2)
                    {
                        GpsEnabled = false;
                        OnStatusChanged?.Invoke($"{Name}: GPS отключен!");
                    }

                    if (random.NextDouble() < 0.1)
                    {
                        Crash();
                        return;
                    }

                    OnStatusChanged?.Invoke($"{Name}: летит... (шаг {i + 1})");
                }

                Land();
            });
        }

        private void Land()
        {
            IsFlying = false;
            OnStatusChanged?.Invoke($"{Name}: приземлился успешно.");
        }

        private void Crash()
        {
            IsBroken = true;
            IsFlying = false;
            OnStatusChanged?.Invoke($"{Name}: авария! Падает...");
            OnCrashed?.Invoke(this);
        }
    }
}
