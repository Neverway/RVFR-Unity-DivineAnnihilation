//===================== (Neverway 2024) Written by Liz M. =====================
//
// Purpose:
// Notes:
//
//=============================================================================

using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName="PawnController_Default", menuName="Neverway/ScriptableObjects/Pawns & Gamemodes/Controllers/PawnController_Default")]
public class PawnController_Default : PawnController
{
    //=-----------------=
    // Public Variables
    //=-----------------=


    //=-----------------=
    // Private Variables
    //=-----------------=
    [HideInInspector] public Vector2 faceDirection; // DA variable to keep track of the entities last facing direction, so we can assign it to the animator


    //=-----------------=
    // Reference Variables
    //=-----------------=


    //=-----------------=
    // Mono Functions
    //=-----------------=
    public override void PawnAwake(Pawn _pawn)
    {
        
    }
    
    public override void PawnUpdate(Pawn _pawn)
    {
        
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
