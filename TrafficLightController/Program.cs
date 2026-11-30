using System;
using System.Threading;
using TrafficLightLib;
using TrafficLightLib.Helpers;
var west = new TrafficLight(4, 3, 2);
var north = new TrafficLight(18, 15, 14);
var east = new TrafficLight(22, 27, 17);
var south = new TrafficLight(11, 9, 10);

Console.WriteLine("Welcome to traffic light controller");

using var gpioControllerProvider = new GpioControllerProvider();
using var cancellationTokenSource = new CancellationTokenSource();
var westTrafficLightController = new TrafficLightController(west, TrafficPhase.RedPhase, gpioControllerProvider);
var northTrafficLightController = new TrafficLightController(north, TrafficPhase.RedPhase, gpioControllerProvider);
var eastTrafficLightController = new TrafficLightController(east, TrafficPhase.RedPhase, gpioControllerProvider);
var southTrafficLightController = new TrafficLightController(south, TrafficPhase.RedPhase, gpioControllerProvider);
var northSouthPair = new TrafficlightControllerPair(northTrafficLightController, southTrafficLightController);
var eastWestPair = new TrafficlightControllerPair(eastTrafficLightController, westTrafficLightController);
var machine = new TrafficLightMachine(northSouthPair, eastWestPair);
machine.StatusMessage += OnStatusMessage;
Console.CancelKeyPress += OnCancelKeyPress;

Console.WriteLine("Traffic light running. Press Ctrl+C to stop.");

try
{
    await machine.RunAsync(cancellationTokenSource.Token);
}
catch (OperationCanceledException) when (cancellationTokenSource.IsCancellationRequested)
{
    Console.WriteLine("Traffic light stopped.");
}
finally
{
    machine.StatusMessage -= OnStatusMessage;
    Console.CancelKeyPress -= OnCancelKeyPress;
}

return;

void OnCancelKeyPress(object sender, ConsoleCancelEventArgs eventArgs)
{
    eventArgs.Cancel = true;
    cancellationTokenSource.Cancel();
}

void OnStatusMessage(object sender, TrafficLightStatusMessageArgs eventArgs)
{
    Console.WriteLine(eventArgs.Message);
}

