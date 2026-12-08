using Content.Shared._ES.NewGun.Hitscan;
using Robust.Client.GameObjects;
using Robust.Shared.Map;
using Robust.Shared.Prototypes;
using Robust.Shared.Timing;

namespace Content.Client._ES.NewGun;

/// <summary>
/// Spawns projectile visuals and updates them every frame.
/// </summary>
public sealed partial class ProjectileVisualsSystem : EntitySystem
{
    [Dependency] private IGameTiming _timing = default!;
    [Dependency] private TransformSystem _transform = default!;

    public void SpawnProjectileVisual(EntProtoId<NGProjectileVisualsComponent> proto, MapCoordinates from, MapCoordinates to)
    {
        if (!_timing.IsFirstTimePredicted)
            return;

        var visuals = Spawn(proto, from);
        if (!TryComp<NGProjectileVisualsComponent>(visuals, out var visualsComp))
        {
            Log.Warning("Spawned projectile visual does not have NGProjectileVisualsComponent.");
            return;
        }

        _transform.SetWorldRotationNoLerp(visuals, (to.Position - from.Position).ToWorldAngle());
        visualsComp.Direction = (to.Position - from.Position).Normalized();
        visualsComp.DistanceRemaining = (to.Position - from.Position).Length();
    }

    public override void FrameUpdate(float frameTime)
    {
        base.Update(frameTime);
        var query = EntityQueryEnumerator<NGProjectileVisualsComponent>();
        while (query.MoveNext(out var uid, out var visualsComp))
        {
            _transform.SetWorldPosition(uid, _transform.GetWorldPosition(uid) + visualsComp.Direction * visualsComp.Speed * frameTime);
            visualsComp.DistanceRemaining -= visualsComp.Speed * frameTime;
            if (visualsComp.DistanceRemaining <= 0)
                QueueDel(uid);
        }
    }

    [SubscribeLocalEvent]
    private void OnHitscan(Entity<NGHitscanComponent> entity, ref HitscanEvent args)
    {
        if (!TryComp<NGHitscanProjectileVisualsComponent>(entity, out var hitscanVisualsComp))
            return;
        SpawnProjectileVisual(hitscanVisualsComp.Proto, args.From, args.To);
    }
}