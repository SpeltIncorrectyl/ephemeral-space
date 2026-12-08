using System.Numerics;

namespace Content.Shared._ES.NewGun.Hitscan;

/// <summary>
/// This component is for an entity which is used to visually show the result of a hitscan.
/// For example, it could be a bullet.
/// It has to be in shared but it is only spawned on the client and it is moved every frame.
/// </summary>
[RegisterComponent]
public sealed partial class NGProjectileVisualsComponent : Component
{
    [DataField(required: true)]
    public float Speed;

    [DataField]
    public Vector2 Direction;

    [DataField]
    public float DistanceRemaining;
}