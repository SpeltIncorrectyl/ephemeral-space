using Content.Shared._ES.NewGun;
using Content.Shared._ES.NewGun.Hitscan;
using Robust.Shared.Map;

namespace Content.Server._ES.NewGun;

public sealed partial class ServerHitscanSystem : HitscanSystem
{
    protected override HitscanResult? EvaluateHitscan(EntityUid shooter, Entity<NGGunComponent, NGHitscanGunComponent> gun, HitscanResult result)
    {
        // if there is no target don't even bother correcting it
        if (result.Victim is not { } victim)
            return result;

        // aim for the client's reported victim and see what we actually hit
        return ComputeHitscan(gun, shooter, Trans.ToMapCoordinates(Transform(victim).Coordinates));
    }

    protected override void AfterSuccessfulHitscanRequest(EntityUid shooter, Entity<NGGunComponent, NGHitscanGunComponent> gun, MapCoordinates target)
    {
        // the client already did try shoot
        // now do it on the server to process things like ammo and shoot delay
        Shoot.TryShoot(gun, shooter, target);
    }
}