using System;
using TrafficLightLib;
using TrafficLightLib.Helpers;

var trafficLight = new TrafficLight(4, 3, 2);
var trafficLight1 = new TrafficLight(18, 15, 14);
var trafficLight2 = new TrafficLight(22, 27, 17);
var trafficLight3 = new TrafficLight(11, 9, 10);

Console.WriteLine("Welcome to traffic light controller");

using var trafficLightController = new TrafficLightController(trafficLight, TrafficPhase.RedPhase);
using var trafficLightController1 = new TrafficLightController(trafficLight1, TrafficPhase.RedYellowPhase);
using var trafficLightController2 = new TrafficLightController(trafficLight2, TrafficPhase.YellowPhase);
using var trafficLightController3 = new TrafficLightController(trafficLight3, TrafficPhase.GreenPhase);
Console.WriteLine("Traffic light initialized. Press any key to exit.");
Console.ReadKey();
