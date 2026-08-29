using System.Linq;
using System.Numerics;
using Content.Shared._ES.NewGun.Fetch;
using Content.Shared.Physics;
using Robust.Shared.Map;
using Robust.Shared.Physics;
using Robust.Shared.Physics.Systems;
using Robust.Shared.Prototypes;
using Robust.Shared.Serialization;
using Robust.Shared.Timing;
using Robust.Shared.Utility;

namespace Content.Shared._ES.NewGun.Hitscan;

public abstract partial class HitscanSystem : EntitySystem
{
    [Dependency] protected SharedTransformSystem Trans = default!;
    [Dependency] private SharedPhysicsSystem _physics = default!;
    [Dependency] private FetchGunSystem _fetch = default!;
    [Dependency] private ShootSystem _shoot = default!;

    public override void Initialize()
    {
        base.Initialize();
        SubscribeAllEvent<RequestShootHitscanMessage>(OnRequestShootHitscan);
    }

    /// <summary>
    /// See if a gun is a hitscan gun.
    /// If it is, return its component.
    /// </summary>
    public Entity<NGGunComponent, NGHitscanGunComponent>? GetHitscanGun(Entity<NGGunComponent> gun)
    {
        if (!TryComp<NGHitscanGunComponent>(gun, out var hitscanGunComp))
            return null;

        return (gun, gun.Comp, hitscanGunComp);
    }

    /// <summary>
    /// Spawn a hitscan entity to raise events on.
    /// The entity is spawned in nullspace and is not networked.
    /// </summary>
    public Entity<NGHitscanComponent>? SpawnHitscan(Entity<NGGunComponent, NGHitscanGunComponent> gun)
    {
        var ev = new GetHitscanEvent();
        RaiseLocalEvent(gun, ref ev);
        if (ev.Proto is not { } proto)
            return null;

        var hitscan = Spawn(proto);
        if (!TryComp<NGHitscanComponent>(hitscan, out var hitscanComp))
        {
            Log.Warning("Hitscan spawned without NGHitscanComponent");
            Del(hitscan);
            return null;
        }

        return (hitscan, hitscanComp);
    }

    /// <summary>
    /// Compute a hitscan and find the hit entity.
    /// Has no side effects (the hitscan isn't animated, there is no damage dealt, e.c.t.)
    /// </summary>
    public EntityUid? ComputeHitscanVictim(Entity<NGHitscanGunComponent> gun, EntityUid user, MapCoordinates target)
    {
        var userPos = Trans.ToMapCoordinates(Transform(user).Coordinates).Position;
        var direction = (target.Position - userPos).Normalized();
        var ray = new CollisionRay(userPos, direction, (int)gun.Comp.CollisionMask);
        var victims = _physics.IntersectRay(target.MapId, ray, gun.Comp.MaxDistance, user, false);
        if (victims.Count() == 0)
            return null;
        return victims.MinBy(x => x.Distance).HitEntity;
    }

    protected abstract EntityUid? EvaluateHitscan(Entity<NGHitscanGunComponent> gun, EntityUid user, EntityUid victim);

    private void OnRequestShootHitscan(RequestShootHitscanMessage msg)
    {
        var user = GetEntity(msg.User);
        if (_fetch.GetGun(user) is not { } gun)
            return;
        if (!_shoot.CanShoot(gun, user))
            return;
        if (GetHitscanGun(gun) is not { } hitscanGun)
            return;
        var maybeVictim = GetEntity(msg.Victim);
        if (maybeVictim is { } victim)
            maybeVictim = EvaluateHitscan((hitscanGun.Owner, hitscanGun.Comp2), user, victim);

        var from = Trans.ToMapCoordinates(Transform(user).Coordinates);
        var direction = (msg.Target.Position - from.Position).Normalized();
        var target = new MapCoordinates(from.Position + direction * hitscanGun.Comp2.MaxDistance, from.MapId);

        if (maybeVictim is { } victim2)
            target = Trans.ToMapCoordinates(Transform(victim2).Coordinates);

        if (SpawnHitscan(hitscanGun) is not { } hitscan)
        {
            Log.Warning($"Failed to spawn hitscan for hitscan gun entity {hitscanGun.Owner}.");
            return;
        }

        if (maybeVictim is { } victim3)
        {
            var ev1 = new HitscanHitEvent(victim3);
            RaiseLocalEvent(hitscan, ref ev1);
        }

        var ev2 = new HitscanEvent(from, target, user);
        RaiseLocalEvent(hitscan, ref ev2);

        Del(hitscan);

        _shoot.AfterShoot(gun, user);
    }

    [SubscribeLocalEvent]
    private void OnGetHitscan(Entity<NGInnateHitscanComponent> ent, ref GetHitscanEvent args)
    {
        args.Proto ??= ent.Comp.Proto;
    }
}

/// <summary>
/// Event raised on hitsan guns to find the prototype for the hitscan they want to shoot
/// </summary>
[ByRefEvent]
public record struct GetHitscanEvent(EntProtoId<NGHitscanComponent>? Proto = null);

/// <summary>
/// Raised on the hitscan when it hits an entity.
/// </summary>
[ByRefEvent]
public record struct HitscanHitEvent(EntityUid Victim);

/// <summary>
/// 
/// </summary>
[ByRefEvent]
public record struct HitscanEvent(MapCoordinates From, MapCoordinates To, EntityUid User);

/// <summary>
/// This message is raised when a client wants to shoot a hitscan.
/// The victim is an optional field, which is the entity they hit.
/// Sometimes they shoot out into space and hit nothing so in that case it is null.
/// The target is where they clicked and if there is no victim then the hitscan visual is spawned in that direction.
/// Interestingly, we don't send a gun entity because the server can figure that out on its own.
/// And if it does that then the client can't spoof it and shoot someone with a gun they don't control.
/// </summary>
[Serializable, NetSerializable]
public sealed partial class RequestShootHitscanMessage(NetEntity user, NetEntity? victim, MapCoordinates target) : EntityEventArgs
{
    public NetEntity User = user;
    public NetEntity? Victim = victim;
    public MapCoordinates Target = target;
}