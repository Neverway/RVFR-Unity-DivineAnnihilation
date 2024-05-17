//===================== (Neverway 2024) Written by Liz M. =====================
//
// Purpose: This script serves as a base class for controlling pawns in the game
// Notes:
//
//=============================================================================

using UnityEngine;

public abstract class PawnController : ScriptableObject
{
    //=-----------------=
    // Public Variables
    //=-----------------=
    public abstract void PawnAwake(Pawn _pawn);
    public abstract void PawnUpdate(Pawn _pawn);
    public abstract void PawnFixedUpdate(Pawn _pawn);


    //=-----------------=
    // Private Variables
    //=-----------------=


    //=-----------------=
    // Reference Variables
    //=-----------------=


    //=-----------------=
    // Mono Functions
    //=-----------------=

    
    //=-----------------=
    // Internal Functions
    //=-----------------=


    //=-----------------=
    // External Functions
    //=-----------------=
}
