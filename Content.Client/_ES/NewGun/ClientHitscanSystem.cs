using Content.Shared._ES.NewGun;
using Content.Shared._ES.NewGun.Hitscan;
using Robust.Shared.Map;
using Robust.Shared.Timing;

namespace Content.Client._ES.NewGun;

/// <summary>
/// Client-side system that listens to <see cref="PullTriggerEvent"/> on a <see cref="NGHitscanGunComponent"/> and performs a hitscan shoot.
/// 'Hitscan shoot' is a message that is predicted and sent to the server for shooting a hitscan at a specific entity or missing.
/// There are other ways a gun can be shot, like shooting a grenade out of a grenade launcher, but these get different messages.
/// They all respond to the <see cref="PullTriggerEvent"/> though.
/// </summary>
public sealed partial class ClientHitscanSystem : HitscanSystem
{
    [SubscribeLocalEvent]
    private void OnTriggerPulled(Entity<NGHitscanGunComponent> gun, ref PulledTriggerEvent args)
    {
        var victim = ComputeHitscanVictim(gun, args.User, args.Target);
        RaisePredictiveEvent(new RequestShootHitscanMessage(GetNetEntity(args.User), GetNetEntity(victim), args.Target));
    }

    protected override EntityUid? EvaluateHitscan(Entity<NGHitscanGunComponent> gun, EntityUid user, EntityUid victim)
    {
        // we don't need to double check our own hitscan
        return victim;
    }
}