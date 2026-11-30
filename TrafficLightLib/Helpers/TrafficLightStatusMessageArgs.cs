using System;

namespace TrafficLightLib.Helpers;

public class TrafficLightStatusMessageArgs : EventArgs
{
    public TrafficLightStatusMessageArgs(string message, TrafficPhase phase)
    {
        Message = message;
        TrafficPhase = phase;
    }
    
    public string Message { get; }
    public TrafficPhase TrafficPhase { get; }
}