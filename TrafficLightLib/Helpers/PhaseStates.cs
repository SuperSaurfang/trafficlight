namespace TrafficLightLib.Helpers;

public record PhaseState(TrafficPhase MainPhase, TrafficPhase CounterPart, ActiveTrafficLight ActiveTrafficLight);

public sealed record GreenPhaseState(ActiveTrafficLight ActiveTrafficLight) : PhaseState(TrafficPhase.GreenPhase, TrafficPhase.RedPhase, ActiveTrafficLight);
public sealed record YellowPhaseState(ActiveTrafficLight ActiveTrafficLight): PhaseState(TrafficPhase.YellowPhase, TrafficPhase.RedPhase, ActiveTrafficLight);
public sealed record RedPhaseState(ActiveTrafficLight ActiveTrafficLight): PhaseState(TrafficPhase.RedPhase, TrafficPhase.RedPhase, ActiveTrafficLight);
public sealed record RedYellowPhase(ActiveTrafficLight ActiveTrafficLight): PhaseState(TrafficPhase.RedYellowPhase, TrafficPhase.RedPhase, ActiveTrafficLight);