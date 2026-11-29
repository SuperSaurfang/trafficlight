using System;
using System.Threading;
using System.Threading.Tasks;
using TrafficLightLib;
using TrafficLightLib.Helpers;

namespace TrafficLightController
{
    class Program
    {
        static async Task Main(string[] args)
        {
            var trafficLight = new TrafficLight(4, 3, 2);
            var trafficLight1 = new TrafficLight(18, 15, 14);
            var trafficLight2 = new TrafficLight(22, 27, 17);
            var trafficLight3 = new TrafficLight(11, 9, 10);

            Console.WriteLine("Welcome to traffic light controller");

            using(var trafficLightController = new TrafficLightLib.TrafficLightController(trafficLight3, TrafficPhase.RedPhase))
            {
                trafficLightController.TrafficLightStatusMessageHandler += StatusMessageEvent;
                Console.WriteLine("Initial Staus:");
                PrintStatus(trafficLightController);
                Console.WriteLine("Start task");
                var tokenSource = new CancellationTokenSource();
                var task = trafficLightController.StartTrafficLight(tokenSource.Token);
                
                Console.CancelKeyPress += (object sender, ConsoleCancelEventArgs args) =>
                {
                    tokenSource.Cancel();
                    task.Wait();
                    
                    Console.WriteLine($"Task completed: {task.IsCompleted}");
                    Console.WriteLine("Bye");
                };

                Console.WriteLine($"Task completed: {task.IsCompleted}");
                var result = await task;
                Console.WriteLine($"Result: {result}");
                Console.ReadKey();
            }
            Console.ReadKey();
        }

        private static void StatusMessageEvent(object sender, TrafficLightStatusMessageArgs args)
        {
            Console.WriteLine($"Controller: {args.ControllerGuid} send message: {args.Message} and has phase: {args.TrafficPhase}");
        }

        private static void PrintStatus(TrafficLightLib.TrafficLightController controller)
        {
            Console.WriteLine($"Redsignal: {controller.TrafficLight.RedSignal.Status}");
            Console.WriteLine($"Yellowsignal: {controller.TrafficLight.YellowSignal.Status}");
            Console.WriteLine($"Greensignal: {controller.TrafficLight.GreenSignal.Status}");
        }
    }
}
