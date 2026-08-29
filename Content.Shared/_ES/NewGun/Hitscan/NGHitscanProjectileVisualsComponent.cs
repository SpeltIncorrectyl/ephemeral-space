using Robust.Shared.GameStates;
using Robust.Shared.Prototypes;

namespace Content.Shared._ES.NewGun.Hitscan;

/// <summary>
/// This hitscan entity spawns a projectile visuals entity on the client.
/// It is directly spawned by the shooting client while predicting. 
/// Then the server will send to other clients telling them to spawn their own versions.
/// </summary>
[RegisterComponent, NetworkedComponent, AutoGenerateComponentState]
public sealed partial class NGHitscanProjectileVisualsComponent : Component
{
    [DataField(required: true), AutoNetworkedField]
    public EntProtoId<NGProjectileVisualsComponent> Proto;
}