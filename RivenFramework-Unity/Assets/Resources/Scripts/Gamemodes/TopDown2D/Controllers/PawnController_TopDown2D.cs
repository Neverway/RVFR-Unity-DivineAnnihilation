//===================== (Neverway 2024) Written by Liz M. =====================
//
// Purpose: This script serves as a controller for pawns in a top-down 2D game
// (Originally created for DA)
// Notes:
//
//=============================================================================

using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PawnController_TopDown2D : PawnController
{
    //=-----------------=
    // Public Variables
    //=-----------------=


    //=-----------------=
    // Private Variables
    //=-----------------=
    protected static readonly int MoveX = Animator.StringToHash("MoveX");
    protected static readonly int MoveY = Animator.StringToHash("MoveY");
    protected static readonly int LastX = Animator.StringToHash("LastX");
    protected static readonly int LastY = Animator.StringToHash("LastY");


    //=-----------------=
    // Reference Variables
    //=-----------------=
    protected GameInstance gameInstance;
    protected Rigidbody2D pawnRigidbody2D;
    protected Animator animator;
    protected Pawn_Inventory pawnInventory;
    [SerializeField] private GameObject interactionPrefab;


    //=-----------------=
    // Mono Functions
    //=-----------------=
    public override void PawnAwake(Pawn _pawn)
    {
        gameInstance = FindObjectOfType<GameInstance>();
        GetReferences(_pawn);
    }
    
    public override void PawnUpdate(Pawn _pawn)
    {
        if (_pawn.isPaused) return;
    }

    public override void PawnFixedUpdate(Pawn _pawn)
    {
        //if (!_pawn.isPossessed) return;
        if (_pawn.isPaused) return;
        
    }

    //=-----------------=
    // Internal Functions
    //=-----------------=
    private void GetReferences(Pawn _pawn)
    {
        pawnRigidbody2D = _pawn.GetComponent<Rigidbody2D>();
        animator = _pawn.GetComponent<Animator>();
        animator.runtimeAnimatorController = _pawn.currentState.animationController;
        pawnInventory = _pawn.GetComponent<Pawn_Inventory>();
        //_pawn.currentState = _pawn.defaultState.data;
        _pawn.OnPawnHeal += OnPawnHeal;
        _pawn.OnPawnHurt += OnPawnHurt;
        _pawn.OnPawnDeath += OnPawnDeath;
        
    }

    private void OnPawnHeal()
    {
        animator.Play("Heal");
    }

    private void OnPawnHurt()
    {
        animator.Play("Hurt");
    }

    private void OnPawnDeath()
    {
        animator.Play("Knockout");
    }

    protected void Interact(Pawn _pawn)
    {
        // Get interaction direction
        var directionalRotation = _pawn.faceDirection.y switch
        {
            1 => 0,
            -1 => 180,
            _ => _pawn.faceDirection.x switch
            {
                1 => -90,
                -1 => 90,
                _ => 0
            }
        };
    
        // Create interaction trigger
        var interactionTrigger = Instantiate(interactionPrefab, _pawn.transform.position, Quaternion.Euler(0, 0, directionalRotation));
        interactionTrigger.GetComponent<Trigger2D_Interaction>().targetPawn = _pawn;
        interactionTrigger.GetComponent<Object_DepthAssigner>().depthLayer = _pawn.GetComponent<Object_DepthAssigner>().depthLayer;
        Destroy(interactionTrigger, 0.15f);
    }
    
    protected void UpdateMovement(Pawn _pawn, Vector2 _movement)
    {
        // Update object position
        var position = _pawn.transform.position;
        pawnRigidbody2D = _pawn.GetComponent<Rigidbody2D>();
        if (pawnRigidbody2D)
        {
            Debug.LogWarning("moving");
            pawnRigidbody2D.MovePosition(position + new Vector3(
                _movement.x, 
                _movement.y, 
                position.z) * (_pawn.currentState.movementSpeed * Time.fixedDeltaTime));
        }

        _pawn.faceRotation = GetFaceRotation(_pawn, -90);
    }
    
    protected void UpdateAnimator(Pawn _pawn, Vector2 _movement)
    {
        if (!animator || !animator.enabled) return;
        // Set Animator Moving Direction
        animator.SetFloat(MoveX, _movement.x);
        animator.SetFloat(MoveY, _movement.y);
        // Set Animator Idling Direction
        if (_movement.x != 0 || _movement.y != 0)
        {
            _pawn.faceDirection = _movement; 
        }
        animator.SetFloat(LastX, _pawn.faceDirection.x);
        animator.SetFloat(LastY, _pawn.faceDirection.y);
    }


    //=-----------------=
    // External Functions
    //=-----------------=
    public Quaternion GetFaceRotation(Pawn _pawn)
    {
        // Calculate the angle based on the _pawn.currentState._pawn.faceDirection vector
        float angle = Mathf.Atan2(_pawn.faceDirection.y, _pawn.faceDirection.x) * Mathf.Rad2Deg;
    
        // Create a Quaternion representing the rotation
        Quaternion rotation = Quaternion.Euler(new Vector3(0, 0, angle));

        return rotation;
    }

    public Quaternion GetFaceRotation(Pawn _pawn, int zRotationOffset)
    {
        // Calculate the angle based on the _pawn.currentState._pawn.faceDirection vector
        float angle = Mathf.Atan2(_pawn.faceDirection.y, _pawn.faceDirection.x) * Mathf.Rad2Deg;
    
        // Create a Quaternion representing the rotation
        Quaternion rotation = Quaternion.Euler(new Vector3(0, 0, angle+zRotationOffset));

        return rotation;
    }
}
