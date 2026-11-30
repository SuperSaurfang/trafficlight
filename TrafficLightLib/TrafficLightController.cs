using System;
using System.Device.Gpio;
using TrafficLightLib.Helpers;

namespace TrafficLightLib;

public class TrafficLightController
{
    private readonly GpioControllerProvider _provider;

    public TrafficLight TrafficLight { get; }

    public TrafficPhase CurrentPhase { get; private set; }

    public TrafficLightController(TrafficLight trafficLight, TrafficPhase initialPhase, GpioControllerProvider provider)
    {
        TrafficLight = trafficLight ?? throw new ArgumentNullException(nameof(trafficLight));
        if (!Enum.IsDefined(initialPhase))
        {
            throw new ArgumentOutOfRangeException(nameof(initialPhase));
        }

        _provider = provider;
        SetupPins();
        SwitchPhase(initialPhase);
    }

    public void SwitchPhase(TrafficPhase trafficPhase)
    {
        //Nothing do to if traffic phase is already current phase, to reduce write operations on gpio controller
        if (CurrentPhase == trafficPhase) return;
        
        switch (trafficPhase)
        {
            case  TrafficPhase.RedPhase:
                _provider.GpioController.Write(TrafficLight.RedSignal.Pin, PinValue.High);
                
                _provider.GpioController.Write(TrafficLight.YellowSignal.Pin, PinValue.Low);
                break;
            case TrafficPhase.RedYellowPhase:
                _provider.GpioController.Write(TrafficLight.YellowSignal.Pin, PinValue.High);
                break;
            case  TrafficPhase.GreenPhase:
                _provider.GpioController.Write(TrafficLight.GreenSignal.Pin, PinValue.High);
                
                _provider.GpioController.Write(TrafficLight.YellowSignal.Pin, PinValue.Low);
                _provider.GpioController.Write(TrafficLight.RedSignal.Pin, PinValue.Low);
                break;
            case  TrafficPhase.YellowPhase:
                _provider.GpioController.Write(TrafficLight.YellowSignal.Pin, PinValue.High);
                
                _provider.GpioController.Write(TrafficLight.GreenSignal.Pin, PinValue.Low);
                break;
            default:
                throw new ArgumentOutOfRangeException(nameof(trafficPhase), trafficPhase, null);
        }
        CurrentPhase = trafficPhase;
    }

    public void SwitchOff()
    {
        _provider.GpioController.Write(TrafficLight.RedSignal.Pin, PinValue.Low);
        _provider.GpioController.Write(TrafficLight.YellowSignal.Pin, PinValue.Low);
        _provider.GpioController.Write(TrafficLight.GreenSignal.Pin, PinValue.Low);
    }

    private void SetupPins()
    {
        _provider.GpioController.OpenPin(TrafficLight.RedSignal.Pin, PinMode.Output);
        _provider.GpioController.OpenPin(TrafficLight.YellowSignal.Pin, PinMode.Output);
        _provider.GpioController.OpenPin(TrafficLight.GreenSignal.Pin, PinMode.Output);
    }
}