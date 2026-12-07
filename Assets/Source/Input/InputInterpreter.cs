using System;
using UnityEngine;

public static class InputInterpreter
{
    public static PlayerInput ReadInputValues(InputActions actions)
    {
        Vector2 movingDirection = actions.Player.Move.ReadValue<Vector2>();
        Vector2 lookingDelta = actions.Player.Look.ReadValue<Vector2>();

        return new PlayerInput()
        {
            MovingDirection = new(movingDirection.x, 0f, movingDirection.y),
            LookingDelta = new Vector2(lookingDelta.x, lookingDelta.y),
            Attacked = actions.Player.Attack.WasPressedThisFrame(),
            Interacted = actions.Player.Interact.WasPressedThisFrame(),
            Crouching = actions.Player.Crouch.IsPressed(),
            Jumped = actions.Player.Jump.WasPressedThisFrame(),
            Sprinting = actions.Player.Sprint.IsPressed(),
            SpawnedEnemy = actions.Player.SpawnEnemy.WasPressedThisFrame(),
        };
    }
}
