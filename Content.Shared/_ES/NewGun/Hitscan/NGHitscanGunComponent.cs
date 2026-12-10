using Content.Shared.Physics;
using Robust.Shared.GameStates;

namespace Content.Shared._ES.NewGun.Hitscan;

/// <summary>
/// This gun shoots hitscans.
/// </summary>
[RegisterComponent, NetworkedComponent]
public sealed partial class NGHitscanGunComponent : Component
{
    /// <summary>
    /// Collision mask for things the hitscan can interact with.
    /// </summary>
    [DataField]
    public CollisionGroup CollisionMask = CollisionGroup.BulletImpassable;

    /// <summary>
    /// The maximum distance the hitscan will travel.
    /// </summary>
    [DataField]
    public float MaxDistance = 50f;
}