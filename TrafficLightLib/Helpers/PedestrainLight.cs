namespace TrafficLightLib.Helpers;

public class PedestrainLight
{
    public PedestrainLight(int greenPin, int redPin, int buttonPin)
    {
        RedSignal = new Signal(SignalColor.Red, redPin);
        GreenSignal = new Signal(SignalColor.Green, greenPin);
        Button = new Button(buttonPin, ButtonType.Push);
    }

    public Signal RedSignal { get; }
    public Signal GreenSignal { get; }
    public Button Button { get; }
}