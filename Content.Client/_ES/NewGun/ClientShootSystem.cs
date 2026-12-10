using Content.Shared._ES.NewGun;
using Content.Shared._ES.NewGun.Fetch;
using Content.Shared.CombatMode;
using Robust.Client.GameObjects;
using Robust.Client.Graphics;
using Robust.Client.Input;
using Robust.Client.Player;
using Robust.Shared.Input;
using Robust.Shared.Map;
using Robust.Shared.Timing;

namespace Content.Client._ES.NewGun;

/// <summary>
/// As far as the server is concerned, all guns are semi-automatic and they shoot when the client decides to pull the trigger.
/// Of course there are automatic guns which fire continuously but as far as the sever is concerned the client is just spamming the trigger.
/// 
/// Semi-automatic means the client will only try to pull the trigger the first time the mouse is pressed.
/// Automatic means the client will pull the trigger every time the gun can shoot while the mouse is pressed.
/// </summary>
public sealed partial class ClientTriggerSystem : EntitySystem
{
    [Dependency] private IGameTiming _timing = default!;
    [Dependency] private IPlayerManager _player = default!;
    [Dependency] private InputSystem _input = default!;
    [Dependency] private IEyeManager _eye = default!;
    [Dependency] private IInputManager _inputMan = default!;
    [Dependency] private TransformSystem _transform = default!;
    [Dependency] private FetchGunSystem _fetch = default!;
    [Dependency] private ShootSystem _shoot = default!;

    public override void Update(float frameTime)
    {
        base.Update(frameTime);

        if (!_timing.IsFirstTimePredicted)
            return;

        if (_player.LocalEntity is not { } user)
            return;

        if (_fetch.GetGun(user) is not { } gun)
            return;

        if (!_shoot.CanShoot(gun, user))
            return;

        var shootKey = gun.Comp.PrimaryUseKey ? EngineKeyFunctions.Use : EngineKeyFunctions.UseSecondary;
        var isShootKeyHeld = _input.CmdStates.GetState(shootKey) == BoundKeyState.Down;

        var triggerComp = EnsureComp<NGTriggerComponent>(gun);
        var isTriggerAlreadyHeld = triggerComp.TriggerHeld;
        triggerComp.TriggerHeld = isShootKeyHeld;
        if (gun.Comp.SemiAutomatic && isTriggerAlreadyHeld)
            return;

        if (!TryComp<CombatModeComponent>(user, out var combatModeComp) || !combatModeComp.IsInCombatMode)
            return;

        if (!isShootKeyHeld)
            return;

        if (GetTarget() is not { } target)
            return;

        var ev = new PulledTriggerEvent(user, target);
        RaiseLocalEvent(gun, ref ev);
    }

    /// <summary>
    /// Find out where this client is aiming their gun at.
    /// </summary>
    public MapCoordinates? GetTarget()
    {
        var mousePos = _eye.PixelToMap(_inputMan.MouseScreenPosition);
        if (mousePos.MapId == MapId.Nullspace)
            return null;
        return mousePos;
    }
}

/// <summary>
/// An event which never leaves the client for when the client pulls the trigger on their gun.
/// </summary>
[ByRefEvent]
public record struct PulledTriggerEvent(EntityUid User, MapCoordinates Target);