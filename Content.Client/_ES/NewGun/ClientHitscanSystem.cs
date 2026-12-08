using Content.Shared._ES.NewGun;
using Content.Shared._ES.NewGun.Hitscan;
using Robust.Shared.Map;
using Robust.Shared.Timing;

namespace Content.Client._ES.NewGun;

public sealed partial class ClientHitscanSystem : HitscanSystem
{
    [Dependency] private IGameTiming _timing = default!;

    /// <summary>
    /// Actually shoot a hitscan bullet.
    /// This is only on the client because only the client is supposed to innitiate a hitscan attempt.
    /// </summary>
    public void PerformHitscan(Entity<NGGunComponent, NGHitscanGunComponent> gun, EntityUid user, MapCoordinates target)
    {
        if (!_timing.IsFirstTimePredicted)
            return;

        if (ComputeHitscan(gun, user, target) is not { } result)
            return;

        var netResult = ToNetHitscan(result);
        RaisePredictiveEvent(new RequestHitscanMessage(netResult));
    }

    protected override HitscanResult? EvaluateHitscan(EntityUid shooter, Entity<NGGunComponent, NGHitscanGunComponent> gun, HitscanResult result)
    {
        // always believe ourselves
        return result;
    }

    [SubscribeLocalEvent]
    private void OnShoot(Entity<NGGunComponent> gun, ref ShootEvent args)
    {
        if (GetHitscanGun(gun) is not { } hitscanGun)
            return;

        PerformHitscan(hitscanGun, args.User, args.Target);
    }
}