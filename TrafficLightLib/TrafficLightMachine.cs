using System;
using System.Threading;
using System.Threading.Tasks;
using TrafficLightLib.Helpers;

namespace TrafficLightLib;

public class TrafficLightMachine
{
    private static readonly TimeSpan GreenDuration = TimeSpan.FromSeconds(10);
    private static readonly TimeSpan YellowDuration = TimeSpan.FromSeconds(2);
    private static readonly TimeSpan RedDuration = TimeSpan.FromSeconds(5);
    private static readonly TimeSpan RedYellowDuration = TimeSpan.FromSeconds(2);

    private readonly TrafficlightControllerPair _northSouth;
    private readonly TrafficlightControllerPair _eastWest;

    public PhaseState CurrentState { get; private set; } = new GreenPhaseState(ActiveTrafficLight.NorthSouth);

    public TrafficLightMachine(TrafficlightControllerPair northSouth, TrafficlightControllerPair eastWest)
    {
        _northSouth = northSouth ?? throw new ArgumentNullException(nameof(northSouth));
        _eastWest = eastWest ?? throw new ArgumentNullException(nameof(eastWest));
        ApplyState(CurrentState);
    }

    public void Next()
    {
        CurrentState = CurrentState switch
        {
            GreenPhaseState state => new YellowPhaseState(state.ActiveTrafficLight),
            YellowPhaseState state => new RedPhaseState(state.ActiveTrafficLight),
            RedPhaseState state => new RedYellowPhase(GetOpposite(state.ActiveTrafficLight)),
            RedYellowPhase state => new GreenPhaseState(state.ActiveTrafficLight),
            _ => throw new InvalidOperationException($"Unsupported traffic light state: {CurrentState.GetType().Name}.")
        };

        ApplyState(CurrentState);
    }

    public async Task RunAsync(CancellationToken cancellationToken)
    {
        try
        {
            while (true)
            {
                await Task.Delay(GetCurrentStateDuration(), cancellationToken).ConfigureAwait(false);
                Next();
            }
        }
        finally
        {
            SetAllRed();
        }
    }

    private void SetAllRed()
    {
        _northSouth.SwitchPhase(TrafficPhase.RedPhase);
        _eastWest.SwitchPhase(TrafficPhase.RedPhase);
        CurrentState = new RedPhaseState(CurrentState.ActiveTrafficLight);
    }

    private void ApplyState(PhaseState state)
    {
        switch (state.ActiveTrafficLight)
        {
            case ActiveTrafficLight.NorthSouth:
                _northSouth.SwitchPhase(state.MainPhase);
                _eastWest.SwitchPhase(state.CounterPart);
                break;
            case ActiveTrafficLight.EastWest:
                _eastWest.SwitchPhase(state.MainPhase);
                _northSouth.SwitchPhase(state.CounterPart);
                break;
            default:
                throw new ArgumentOutOfRangeException(nameof(state), state.ActiveTrafficLight, null);
        }
    }

    private TimeSpan GetCurrentStateDuration()
    {
        return CurrentState switch
        {
            GreenPhaseState => GreenDuration,
            YellowPhaseState => YellowDuration,
            RedPhaseState => RedDuration,
            RedYellowPhase => RedYellowDuration,
            _ => throw new InvalidOperationException($"Unsupported traffic light state: {CurrentState.GetType().Name}.")
        };
    }

    private static ActiveTrafficLight GetOpposite(ActiveTrafficLight activeTrafficLight)
    {
        return activeTrafficLight switch
        {
            ActiveTrafficLight.NorthSouth => ActiveTrafficLight.EastWest,
            ActiveTrafficLight.EastWest => ActiveTrafficLight.NorthSouth,
            _ => throw new ArgumentOutOfRangeException(nameof(activeTrafficLight), activeTrafficLight, null)
        };
    }
}