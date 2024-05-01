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
public class AIController_TopDown2D : PawnController
{
    //=-----------------=
    // Public Variables
    //=-----------------=
    public bool following;


    //=-----------------=
    // Private Variables
    //=-----------------=
    private static readonly int MoveX = Animator.StringToHash("MoveX");
    private static readonly int MoveY = Animator.StringToHash("MoveY");
    private static readonly int LastX = Animator.StringToHash("LastX");
    private static readonly int LastY = Animator.StringToHash("LastY");


    //=-----------------=
    // Reference Variables
    //=-----------------=
    private GameInstance gameInstance;
    private Rigidbody2D pawnRigidbody2D;
    private Animator animator;
    private Pawn pawn;
    private Pawn_Inventory pawnInventory;
    private Pawn_Pathfinder pawnPathfinder;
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
        pawnPathfinder = _pawn.GetComponent<Pawn_Pathfinder>();
        if (pawnPathfinder)
        {
            UpdateMovement(_pawn, pawnPathfinder.movement);
        }
    }

    public override void PawnFixedUpdate(Pawn _pawn)
    {
        //if (!_pawn.isPossessed) return;
        if (_pawn.isPaused) return;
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
        
        pawnRigidbody2D = _pawn.GetComponent<Rigidbody2D>();
        animator = _pawn.GetComponent<Animator>();
        animator.runtimeAnimatorController = _pawn.currentState.animationController;
        pawn = _pawn;
        pawnInventory = _pawn.GetComponent<Pawn_Inventory>();
        //_pawn.currentState = _pawn.defaultState.data;
        _pawn.OnPawnHeal += OnPawnHeal;
        _pawn.OnPawnHurt += OnPawnHurt;
        _pawn.OnPawnDeath += OnPawnDeath;
        pawnPathfinder = _pawn.GetComponent<Pawn_Pathfinder>();
        
    }
    
    private void UpdateMovement(Pawn _pawn, Vector2 _movement)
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
    
    private void UpdateAnimator(Pawn _pawn, Vector2 _movement)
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

    private void Interact(Pawn _pawn)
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
        var interactionTrigger = Instantiate(interactionPrefab, pawn.transform.position, Quaternion.Euler(0, 0, directionalRotation));
        interactionTrigger.GetComponent<Trigger2D_Interaction>().targetPawn = pawn;
        interactionTrigger.GetComponent<Object_DepthAssigner>().depthLayer = pawn.GetComponent<Object_DepthAssigner>().depthLayer;
        Destroy(interactionTrigger, 0.15f);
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

    public bool NavigateToPoint(Vector3 _targetPoint)
    {
        bool wasSuccessful = false;
        return wasSuccessful;
    }
}
