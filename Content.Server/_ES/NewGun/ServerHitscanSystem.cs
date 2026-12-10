using Content.Shared._ES.NewGun;
using Content.Shared._ES.NewGun.Hitscan;
using Robust.Shared.Map;

namespace Content.Server._ES.NewGun;

public sealed partial class ServerHitscanSystem : HitscanSystem
{
    protected override EntityUid? EvaluateHitscan(Entity<NGHitscanGunComponent> gun, EntityUid user, EntityUid victim)
    {
        // aim for the client's reported victim and see what we actually hit
        return ComputeHitscanVictim(gun, user, Trans.ToMapCoordinates(Transform(victim).Coordinates));
    }
}