using Content.Shared.Physics;
using Robust.Shared.GameStates;
using Robust.Shared.Physics.Dynamics;

namespace Content.Shared._ES.NewGun.Hitscan;

/// <summary>
/// This marks the entity as a hitscan.
/// The hitscan only exits for a fraction of a tick.
/// It has other components on it for things like dealing damage and it is all evaluated by raising events on this entity.
/// </summary>
[RegisterComponent]
public sealed partial class NGHitscanComponent : Component;