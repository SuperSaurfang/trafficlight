using System;
using System.Collections.Generic;
using System.Text;
using System.Device.Gpio;
using TrafficLightLib.Helpers;

namespace TrafficLightLib;

public class PedestrianLightController
{
    private PedestrainLight PedestrainLight { get; }

    public Guid ControllerGuid { get; }

    private readonly GpioControllerProvider _provider;


    public PedestrianLightController(PedestrainLight pedestrainLight, GpioControllerProvider provider)
    {
        PedestrainLight = pedestrainLight;
        ControllerGuid = Guid.NewGuid();
        _provider = provider;
        SetupPin();

        _provider.GpioController.Write(PedestrainLight.RedSignal.Pin, PinValue.High);
        _provider.GpioController.Write(PedestrainLight.GreenSignal.Pin, PinValue.Low);
    }

    protected void SetupPin()
    {
        _provider.GpioController.OpenPin(PedestrainLight.RedSignal.Pin, PinMode.Output);
        _provider.GpioController.OpenPin(PedestrainLight.GreenSignal.Pin, PinMode.Output);
        _provider.GpioController.OpenPin(PedestrainLight.Button.Pin, PinMode.Input);
        _provider.GpioController.RegisterCallbackForPinValueChangedEvent(PedestrainLight.Button.Pin, PinEventTypes.Rising, PinChangeEvent);
    }
    
    public virtual void PinChangeEvent(object sender, PinValueChangedEventArgs args)
    {
        switch (args.ChangeType)
        {
            case PinEventTypes.Falling:
                break;
            case PinEventTypes.Rising:
                break;
            case PinEventTypes.None:
            default:
                break;
        }
        _provider.GpioController.Write(PedestrainLight.GreenSignal.Pin, PinValue.High);
        _provider.GpioController.Write(PedestrainLight.RedSignal.Pin, PinValue.Low);
    }
}