using System;

namespace TrafficLightLib.Helpers;

public class Button
{
    public Button(int pin, ButtonType buttonType) 
    {
        ButtonType = buttonType;
        Pin = pin;
    }
    
    public ButtonType ButtonType { get; }

    public int Pin { get; }
}