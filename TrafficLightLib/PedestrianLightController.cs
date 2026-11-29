using System;
using System.Collections.Generic;
using System.Text;
using System.Device.Gpio;
using TrafficLightLib.Helpers;

namespace TrafficLightLib;

public class PedestrianLightController : IDisposable
{
    private PedestrainLight PedestrainLight { get; }

    public Guid ControllerGuid { get; }

    private GpioController controller;
    private bool isDisposed = false;


    public PedestrianLightController(PedestrainLight pedestrainLight)
    {
        PedestrainLight = pedestrainLight;
        ControllerGuid = Guid.NewGuid();
        controller = new GpioController();
        SetupPin();

        controller.Write(PedestrainLight.RedSignal.Pin, PinValue.High);
        controller.Write(PedestrainLight.GreenSignal.Pin, PinValue.Low);
    }

    protected void SetupPin()
    {
        controller.OpenPin(PedestrainLight.RedSignal.Pin, PinMode.Output);
        controller.OpenPin(PedestrainLight.GreenSignal.Pin, PinMode.Output);
        controller.OpenPin(PedestrainLight.Button.Pin, PinMode.Input);
        controller.RegisterCallbackForPinValueChangedEvent(PedestrainLight.Button.Pin, PinEventTypes.Rising, PinChangeEvent);
    }

    #region IDisposable
    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }

    protected virtual void Dispose(bool isDisposing)
    {
        if(!isDisposed)
        {
            if(isDisposing)
            {
                controller.Dispose();
                controller = null;
            }
            isDisposed = true;
        }
    }
    #endregion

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
        controller.Write(PedestrainLight.GreenSignal.Pin, PinValue.High);
        controller.Write(PedestrainLight.RedSignal.Pin, PinValue.Low);
    }
}