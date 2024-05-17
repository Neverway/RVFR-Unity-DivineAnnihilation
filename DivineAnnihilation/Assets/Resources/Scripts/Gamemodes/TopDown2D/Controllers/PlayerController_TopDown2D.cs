//===================== (Neverway 2024) Written by Liz M. =====================
//
// Purpose:
// Notes:
//
//=============================================================================

using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Pathfinding;

[CreateAssetMenu(fileName="PlayerController_TopDown2D", menuName="Neverway/ScriptableObjects/Pawns & Gamemodes/Controllers/PlayerController_TopDown2D")]
public class PlayerController_TopDown2D : PawnController_TopDown2D
{
    //=-----------------=
    // Public Variables
    //=-----------------=


    //=-----------------=
    // Private Variables
    //=-----------------=


    //=-----------------=
    // Reference Variables
    //=-----------------=
    public InputActions.TopDown2DActions topDown2DActions;


    //=-----------------=
    // Mono Functions
    //=-----------------=
    public override void PawnAwake(Pawn _pawn)
    {
        base.PawnAwake(_pawn);
        GetReferences(_pawn);
    }
    
    public override void PawnUpdate(Pawn _pawn)
    {
        //if (!_pawn.isPossessed) return; // I guess we ignore this in the report of the Framework?
        if (topDown2DActions.Pause.WasPressedThisFrame()) gameInstance.UI_ShowPause();
        if (topDown2DActions.Menu.WasPressedThisFrame()) gameInstance.UI_ShowInventory();
        if (topDown2DActions.Interact.WasPressedThisFrame() && _pawn.isNearInteractable) Interact(_pawn);
        base.PawnUpdate(_pawn);
        
        // Switch between walk speed and sprint speed
        if (topDown2DActions.Action.IsPressed())
        {
            _pawn.currentState.movementSpeed = _pawn.defaultState.movementSpeed*_pawn.defaultState.sprintSpeedMultiplier;
        }
        else
        {
            _pawn.currentState.movementSpeed = _pawn.defaultState.movementSpeed; 
        }
        
        // Cycle Actions
        if (pawnInventory)
        {
            if (topDown2DActions.L1.WasPressedThisFrame())
                pawnInventory.CycleAction(-1);
            else if (topDown2DActions.R1.WasPressedThisFrame())
                pawnInventory.CycleAction(1);
            if (topDown2DActions.Interact.WasPressedThisFrame())
                pawnInventory.UseItem();
        }
        var movement = topDown2DActions.Move.ReadValue<Vector2>();
        UpdateMovement(_pawn, movement);
        UpdateAnimator(_pawn, movement);
    }

    public override void PawnFixedUpdate(Pawn _pawn)
    {
        base.PawnFixedUpdate(_pawn);
    }
    

    //=-----------------=
    // Internal Functions
    //=-----------------=
    private void GetReferences(Pawn _pawn)
    {
        _pawn.OnPawnHeal += OnPawnHeal;
        _pawn.OnPawnHurt += OnPawnHurt;
        _pawn.OnPawnDeath += OnPawnDeath;
        topDown2DActions = new InputActions().TopDown2D;
        topDown2DActions.Enable();
    }

    private void OnPawnHeal()
    {
    }

    private void OnPawnHurt()
    {
    }

    private void OnPawnDeath()
    {
    }


    //=-----------------=
    // External Functions
    //=-----------------=
    public bool NavigateToPoint(Vector3 _targetPoint)
    {
        bool wasSuccessful = false;
        return wasSuccessful;
    }
}
