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

[CreateAssetMenu(fileName="AIController_TopDown2D", menuName="Neverway/ScriptableObjects/Pawns & Gamemodes/Controllers/AIController_TopDown2D")]
public class AIController_TopDown2D : PawnController_TopDown2D
{
    //=-----------------=
    // Public Variables
    //=-----------------=
    public bool following;


    //=-----------------=
    // Private Variables
    //=-----------------=


    //=-----------------=
    // Reference Variables
    //=-----------------=
    private Pawn_Pathfinder pawnPathfinder;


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
        base.PawnUpdate(_pawn);
        pawnPathfinder = _pawn.GetComponent<Pawn_Pathfinder>();
        if (pawnPathfinder)
        {
            UpdateMovement(_pawn, pawnPathfinder.movement);
        }
    }

    public override void PawnFixedUpdate(Pawn _pawn)
    {
        base.PawnFixedUpdate(_pawn);
        pawnPathfinder = _pawn.GetComponent<Pawn_Pathfinder>();
        if (pawnPathfinder is null) return;
        if (following)
        {
            pawnPathfinder.UpdatePath();
        }
        else
        {
            pawnPathfinder.CancelPath();
        }
    }
    

    //=-----------------=
    // Internal Functions
    //=-----------------=
    private void GetReferences(Pawn _pawn)
    {
        _pawn.OnPawnHeal += OnPawnHeal;
        _pawn.OnPawnHurt += OnPawnHurt;
        _pawn.OnPawnDeath += OnPawnDeath;
        pawnPathfinder = _pawn.GetComponent<Pawn_Pathfinder>();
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
