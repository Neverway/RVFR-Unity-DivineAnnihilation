//===================== (Neverway 2024) Written by Liz M. =====================
//
// Purpose:
// Notes:
//
//=============================================================================

using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName="PlayerController_TopDown2D", menuName="Neverway/ScriptableObjects/Pawns & Gamemodes/Controllers/PlayerController_TopDown2D")]
public class PlayerController_TopDown2D : PawnController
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
    private GameInstance gameInstance;
    public InputActions.TopDown2DActions topDown2DActions;


    //=-----------------=
    // Mono Functions
    //=-----------------=
    public override void PawnAwake(Pawn _pawn)
    {
        gameInstance = FindObjectOfType<GameInstance>();
        topDown2DActions = new InputActions().TopDown2D;
        topDown2DActions.Enable();
    }
    
    public override void PawnUpdate(Pawn _pawn)
    {
        if (topDown2DActions.Pause.WasPressedThisFrame()) gameInstance.UI_ShowPause();
        
        if (_pawn.isPaused) return;
        
        var movement = topDown2DActions.Move.ReadValue<Vector2>();
        _pawn.Move(new Vector3(
            movement.x, 
            movement.y, 0), "translate");
    }

    public override void PawnFixedUpdate(Pawn _pawn)
    {
        
    }
    

    //=-----------------=
    // Internal Functions
    //=-----------------=


    //=-----------------=
    // External Functions
    //=-----------------=
}
