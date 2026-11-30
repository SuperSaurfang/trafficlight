using System;
using TrafficLightLib.Helpers;

namespace TrafficLightLib;

public class TrafficlightControllerPair
{
    private TrafficLightController LightController1 { get; }
    private TrafficLightController LightController2 { get; }

    public TrafficlightControllerPair(TrafficLightController lightController1, TrafficLightController lightController2)
    {
        LightController1 = lightController1;
        LightController2 = lightController2;
    }

    public void SwitchPhase(TrafficPhase newPhase)
    {
        LightController1.SwitchPhase(newPhase);
        LightController2.SwitchPhase(newPhase);
    }

    public void SwitchOff()
    {
        LightController1.SwitchOff();
        LightController2.SwitchOff();
    }
    
}