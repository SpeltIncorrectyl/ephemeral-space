using Content.Shared._ES.NewGun.Hitscan;
using Robust.Shared.Timing;

namespace Content.Client._ES.NewGun;

/// <summary>
/// Spawns projectile visuals and updates them every frame.
/// </summary>
public sealed partial class ProjectileVisualsSystem : EntitySystem
{
    [Dependency] private IGameTiming _timing = default!;

    [SubscribeLocalEvent]
    private void OnHitscan(Entity<NGHitscanComponent> entity, ref HitscanEvent args)
    {
        if (!_timing.IsFirstTimePredicted)
            return;
        if (!TryComp<NGHitscanProjectileVisualsComponent>(entity, out var hitscanVisuals))
            return;
        SpawnAtPosition(hitscanVisuals.Proto, args.From);
    }
}