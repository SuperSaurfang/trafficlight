using System;

namespace TrafficLightLib.Helpers;

public class Button
{
    public Button(int pin) 
    {
        
        IsPressed = false;
        Pin = pin;
    }
    
    public Guid Id { get; } = Guid.NewGuid();

    public bool  IsPressed { get; set; }

    public int Pin { get; }
}