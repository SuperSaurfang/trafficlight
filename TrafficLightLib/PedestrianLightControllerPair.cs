using System;

namespace TrafficLightLib;

public class PedestrianLightControllerPair
{
    public PedestrianLightController PedestrianLightController1 { get; }
    public PedestrianLightController PedestrianLightController2 { get; }
    
    public PedestrianLightControllerPair(PedestrianLightController pedestrianLightController1, PedestrianLightController pedestrianLightController2)
    {
        PedestrianLightController1 = pedestrianLightController1;
        PedestrianLightController2 = pedestrianLightController2;
    }
}