using System;
using System.Device.Gpio;
using TrafficLightLib.Helpers;

namespace TrafficLightLib;

public class TrafficLightController : IDisposable
{
    private readonly GpioController _controller;
    private bool _isDisposed;

    public TrafficLight TrafficLight { get; }

    public TrafficPhase CurrentPhase { get; private set; }

    public TrafficLightController(TrafficLight trafficLight, TrafficPhase initialPhase)
    {
        TrafficLight = trafficLight ?? throw new ArgumentNullException(nameof(trafficLight));
        if (!Enum.IsDefined(initialPhase))
        {
            throw new ArgumentOutOfRangeException(nameof(initialPhase));
        }

        _controller = new GpioController();
        SetupPins();
        SwitchPhase(initialPhase);
    }

    public void SwitchPhase(TrafficPhase trafficPhase)
    {
        ObjectDisposedException.ThrowIf(_isDisposed, this);

        var redValue = trafficPhase switch
        {
            TrafficPhase.RedPhase or TrafficPhase.RedYellowPhase => PinValue.High,
            TrafficPhase.YellowPhase or TrafficPhase.GreenPhase => PinValue.Low,
            _ => throw new ArgumentOutOfRangeException(nameof(trafficPhase))
        };
        var yellowValue = trafficPhase switch
        {
            TrafficPhase.RedYellowPhase or TrafficPhase.YellowPhase => PinValue.High,
            TrafficPhase.RedPhase or TrafficPhase.GreenPhase => PinValue.Low,
            _ => throw new ArgumentOutOfRangeException(nameof(trafficPhase))
        };
        var greenValue = trafficPhase == TrafficPhase.GreenPhase ? PinValue.High : PinValue.Low;

        _controller.Write(TrafficLight.RedSignal.Pin, redValue);
        _controller.Write(TrafficLight.YellowSignal.Pin, yellowValue);
        _controller.Write(TrafficLight.GreenSignal.Pin, greenValue);
        CurrentPhase = trafficPhase;
    }

    private void SetupPins()
    {
        _controller.OpenPin(TrafficLight.RedSignal.Pin, PinMode.Output);
        _controller.OpenPin(TrafficLight.YellowSignal.Pin, PinMode.Output);
        _controller.OpenPin(TrafficLight.GreenSignal.Pin, PinMode.Output);
    }

    public void Dispose()
    {
        if (_isDisposed)
        {
            return;
        }

        _controller.Dispose();
        _isDisposed = true;
        GC.SuppressFinalize(this);
    }
}