namespace TrafficLightLib;

public class TrafficLightMachine : IStateMachine
{
    private TrafficLightController _south;
    private TrafficLightController _north;
    private TrafficLightController _east;
    private TrafficLightController _west;
    
    private PedestrianLightController _northPedestrian;
    private PedestrianLightController _southPedestrian;

    public TrafficLightMachine(TrafficLightController south, 
        TrafficLightController north, 
        TrafficLightController east, 
        TrafficLightController west, 
        PedestrianLightController northPedestrian, 
        PedestrianLightController southPedestrian)
    {
        _south = south;
        _north = north;
        _east = east;
        _west = west;
        _northPedestrian = northPedestrian;
        _southPedestrian = southPedestrian;
    }
}