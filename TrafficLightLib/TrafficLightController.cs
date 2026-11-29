using System;
using System.Collections.Generic;
using System.Text;
using System.Device.Gpio;
using System.Threading;
using System.Threading.Tasks;
using TrafficLightLib.Helpers;

namespace TrafficLightLib;

public class TrafficLightController : IDisposable
{
  public delegate void TrafficLightStatusMessageDelegate(object sender, TrafficLightStatusMessageArgs args);
  public TrafficLightStatusMessageDelegate TrafficLightStatusMessageHandler { get; set; }

  public TrafficLight TrafficLight { get; }

  public Guid ControllerGuid { get; }

  public TrafficPhase CurrentPhase { get; protected set; }

  protected GpioController Controller;

  private bool _isDisposed;
  private CancellationToken _cancellationToken;
  private System.Timers.Timer _timer;

  public TrafficLightController(TrafficLight trafficLight, TrafficPhase initialPhase)
  {
    TrafficLight = trafficLight;
    ControllerGuid = Guid.NewGuid();
    Controller = new GpioController();
    SetupPin();
    SwitchPhase(initialPhase);
  }

  public void SwitchPhase(TrafficPhase trafficPhase)
  {
    if (_isDisposed)
    {
      return;
    }
    CurrentPhase = trafficPhase;
    switch (trafficPhase)
    {
      case TrafficPhase.RedPhase:
        TrafficLight.RedSignal.Status = SetPinValue(TrafficLight.RedSignal.Pin, PinValue.High);
        TrafficLight.YellowSignal.Status = SetPinValue(TrafficLight.YellowSignal.Pin, PinValue.Low);
        break;
      case TrafficPhase.RedYellowPhase:
        TrafficLight.RedSignal.Status = SetPinValue(TrafficLight.RedSignal.Pin, PinValue.High);
        TrafficLight.YellowSignal.Status = SetPinValue(TrafficLight.YellowSignal.Pin, PinValue.High);
        break;
      case TrafficPhase.YellowPhase:
        TrafficLight.YellowSignal.Status = SetPinValue(TrafficLight.YellowSignal.Pin, PinValue.High);
        TrafficLight.GreenSignal.Status = SetPinValue(TrafficLight.GreenSignal.Pin, PinValue.Low);
        break;
      case TrafficPhase.GreenPhase:
        TrafficLight.RedSignal.Status = SetPinValue(TrafficLight.RedSignal.Pin, PinValue.Low);
        TrafficLight.YellowSignal.Status = SetPinValue(TrafficLight.YellowSignal.Pin, PinValue.Low);
        TrafficLight.GreenSignal.Status = SetPinValue(TrafficLight.GreenSignal.Pin, PinValue.High);
        break;
    }
  }

  protected bool SetPinValue(int pin, PinValue value)
  {
    Controller.Write(pin, value);
    return value == PinValue.High;
  }

  protected void SetupPin()
  { 
    Controller.OpenPin(TrafficLight.RedSignal.Pin, PinMode.Output);
    Controller.OpenPin(TrafficLight.YellowSignal.Pin, PinMode.Output);
    Controller.OpenPin(TrafficLight.GreenSignal.Pin, PinMode.Output);
  }

  #region Dispose
  public void Dispose()
  {
    Dispose(true);
    GC.SuppressFinalize(this);
  }

  protected void Dispose(bool isDisposing)
  {
    if (!_isDisposed)
    {
      if (isDisposing)
      {
        Controller.Dispose();
        Controller = null;
      }
      _isDisposed = true;
    }
  }
  #endregion

  [Obsolete("The State machine runs the Controller")]
  public Task<int> StartTrafficLight(CancellationToken cancellationToken)
  {
    this._cancellationToken = cancellationToken;
    this._cancellationToken.Register(() => {
      _timer.Stop();
    });
    return Task.Run(() => {
      TrafficLoop();
      return 1;
    }, cancellationToken);
  }
  
  [Obsolete]
  private void TrafficLoop()
  {
    _timer = new System.Timers.Timer(5000);
    _timer.Elapsed += (object send, System.Timers.ElapsedEventArgs args) =>
    {
      switch (CurrentPhase)
      {
        case TrafficPhase.RedPhase:
          SwitchPhase(TrafficPhase.RedYellowPhase);
          SendStatusMessage("Activate redsignal and yellowsignal", TrafficPhase.RedYellowPhase);
          _timer.Interval = 2000;
          break;
        case TrafficPhase.RedYellowPhase:
          SwitchPhase(TrafficPhase.GreenPhase);
          SendStatusMessage("Activate greensignal", TrafficPhase.GreenPhase);
          _timer.Interval = 10000;
          break;
        case TrafficPhase.YellowPhase:
          SwitchPhase(TrafficPhase.RedPhase);
          SendStatusMessage("Activate redsignal", TrafficPhase.RedPhase);
          _timer.Interval = 5000;
          break;
        case TrafficPhase.GreenPhase:
          SwitchPhase(TrafficPhase.YellowPhase);
          SendStatusMessage("Activate yellowsignal", TrafficPhase.YellowPhase);
          _timer.Interval = 2000;
          break;
        default:
          break;
      }
    };
    _timer.Start();
  }

  private void SendStatusMessage(string message, TrafficPhase phase)
  {
    TrafficLightStatusMessageHandler?.Invoke(this, new TrafficLightStatusMessageArgs(message, phase, ControllerGuid));
  }
}