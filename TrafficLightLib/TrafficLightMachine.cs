using System;
using System.Threading;
using System.Threading.Tasks;
using TrafficLightLib.Helpers;

namespace TrafficLightLib;

public class TrafficLightMachine
{
    private static readonly TimeSpan GreenDuration = TimeSpan.FromSeconds(10);
    private static readonly TimeSpan YellowDuration = TimeSpan.FromSeconds(2);
    private static readonly TimeSpan RedDuration = TimeSpan.FromSeconds(3);
    private static readonly TimeSpan RedYellowDuration = TimeSpan.FromSeconds(2);

    private readonly TrafficlightControllerPair _northSouth;
    private readonly TrafficlightControllerPair _eastWest;

    public event EventHandler<TrafficLightStatusMessageArgs> StatusMessage;

    public TrafficPhase CurrentPhase { get; private set; } = TrafficPhase.GreenPhase;
    public ActiveTrafficLight ActivePair { get; private set; } = ActiveTrafficLight.NorthSouth;

    public TrafficLightMachine(TrafficlightControllerPair northSouth, TrafficlightControllerPair eastWest)
    {
        _northSouth = northSouth ?? throw new ArgumentNullException(nameof(northSouth));
        _eastWest = eastWest ?? throw new ArgumentNullException(nameof(eastWest));
        ApplyPhase();
    }

    public void Next()
    {
        switch (CurrentPhase)
        {
            case TrafficPhase.GreenPhase:
                CurrentPhase = TrafficPhase.YellowPhase;
                break;
            case TrafficPhase.YellowPhase:
                CurrentPhase = TrafficPhase.RedPhase;
                break;
            case TrafficPhase.RedPhase:
                CurrentPhase = TrafficPhase.RedYellowPhase;
                ActivePair = GetOpposite(ActivePair);
                break;
            case TrafficPhase.RedYellowPhase:
                CurrentPhase = TrafficPhase.GreenPhase;
                break;
            default:
                throw new ArgumentOutOfRangeException(nameof(CurrentPhase), CurrentPhase, null);
        }

        ApplyPhase();
        PublishStatusMessage();
    }

    public async Task RunAsync(CancellationToken cancellationToken)
    {
        try
        {
            cancellationToken.ThrowIfCancellationRequested();
            PublishStatusMessage();

            while (true)
            {
                await Task.Delay(GetCurrentPhaseDuration(), cancellationToken).ConfigureAwait(false);
                Next();
            }
        }
        finally
        {
            SwitchOffAllLights();
        }
    }

    private void SwitchOffAllLights()
    {
        _northSouth.SwitchOff();
        _eastWest.SwitchOff();
    }

    private void ApplyPhase()
    {
        switch (CurrentPhase)
        {
            case TrafficPhase.GreenPhase:
            case TrafficPhase.YellowPhase:
            case TrafficPhase.RedYellowPhase:
                GetActivePair().SwitchPhase(CurrentPhase);
                GetOtherPair().SwitchPhase(TrafficPhase.RedPhase);
                break;
            case TrafficPhase.RedPhase:
                _northSouth.SwitchPhase(TrafficPhase.RedPhase);
                _eastWest.SwitchPhase(TrafficPhase.RedPhase);
                break;
            default:
                throw new ArgumentOutOfRangeException(nameof(CurrentPhase), CurrentPhase, null);
        }
    }

    private TimeSpan GetCurrentPhaseDuration()
    {
        return CurrentPhase switch
        {
            TrafficPhase.GreenPhase => GreenDuration,
            TrafficPhase.YellowPhase => YellowDuration,
            TrafficPhase.RedPhase => RedDuration,
            TrafficPhase.RedYellowPhase => RedYellowDuration,
            _ => throw new ArgumentOutOfRangeException(nameof(CurrentPhase), CurrentPhase, null)
        };
    }

    private TrafficlightControllerPair GetActivePair()
    {
        return ActivePair switch
        {
            ActiveTrafficLight.NorthSouth => _northSouth,
            ActiveTrafficLight.EastWest => _eastWest,
            _ => throw new ArgumentOutOfRangeException(nameof(ActivePair), ActivePair, null)
        };
    }

    private TrafficlightControllerPair GetOtherPair()
    {
        return ActivePair switch
        {
            ActiveTrafficLight.NorthSouth => _eastWest,
            ActiveTrafficLight.EastWest => _northSouth,
            _ => throw new ArgumentOutOfRangeException(nameof(ActivePair), ActivePair, null)
        };
    }

    private void PublishStatusMessage()
    {
        var northSouthPhase = TrafficPhase.RedPhase;
        var eastWestPhase = TrafficPhase.RedPhase;
        if (CurrentPhase != TrafficPhase.RedPhase)
        {
            if (ActivePair == ActiveTrafficLight.NorthSouth)
            {
                northSouthPhase = CurrentPhase;
            }
            else
            {
                eastWestPhase = CurrentPhase;
            }
        }

        var message = $"North/South: {northSouthPhase}, East/West: {eastWestPhase}";
        StatusMessage?.Invoke(this, new TrafficLightStatusMessageArgs(message, CurrentPhase));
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