using System.Collections.ObjectModel;
using System.Windows;
using QuadcopterSimulation1.Models;

namespace QuadcopterSimulation1.ViewModels
{
    public class MainViewModel
    {
        public ObservableCollection<string> Logs { get; set; } = new();
        private Operator operator1;
        private Mechanic mechanic;

        public MainViewModel()
        {
            operator1 = new Operator("Оператор Иван");
            mechanic = new Mechanic();

            var quad1 = new Quadcopter("DJI Phantom");
            var quad2 = new Quadcopter("Mavic Air");

            operator1.AddQuadcopter(quad1);
            operator1.AddQuadcopter(quad2);

            // Используем Dispatcher для безопасного добавления в Logs
            operator1.OnMessage += (msg) =>
            {
                Application.Current.Dispatcher.Invoke(() =>
                {
                    Logs.Add(msg);
                });
            };

            quad1.OnCrashed += (q) => HandleCrash(q);
            quad2.OnCrashed += (q) => HandleCrash(q);
        }

        private void HandleCrash(Quadcopter q)
        {
            Application.Current.Dispatcher.Invoke(() =>
            {
                Logs.Add($"{q.Name} разбился! Механик вызывает ремонт...");
            });

            mechanic.Repair(q);

            Application.Current.Dispatcher.Invoke(() =>
            {
                Logs.Add($"{q.Name} отремонтирован и готов к полету!");
            });
        }

        public void Start()
        {
            operator1.StartAll();
        }
    }
}
