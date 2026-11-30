using System;
using System.Device.Gpio;

namespace TrafficLightLib;

public class GpioControllerProvider : IDisposable
{
    public GpioController GpioController { get; } = new();

    public void Dispose()
    {
        GpioController?.Dispose();
    }
}