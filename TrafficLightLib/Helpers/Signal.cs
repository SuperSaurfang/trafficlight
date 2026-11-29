namespace TrafficLightLib.Helpers;

/// <summary>
/// Signal class to represent a Signal, the TrafficLight struct is build on this struct
/// </summary>
public class Signal
{
    /// <summary>
    /// Creates a new Signal, with the specified parameters
    /// </summary>
    /// <param name="color">The color of the signal</param>
    /// <param name="pin">The pin used by this signal</param>
    public Signal(SignalColor color, int pin) {
        Color = color;
        Pin = pin;
    }

    public SignalColor Color { get; }
    
    public int Pin { get;  }
}