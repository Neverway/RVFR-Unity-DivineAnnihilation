//===================== (Neverway 2024) Written by Liz M. =====================
//
// Purpose:
// Notes:
//
//=============================================================================

using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName="TopDown2DPlayerController", menuName="Neverway/ScriptableObjects/Controllers/TopDown2DPlayerController")]
public class TopDown2DPlayerController : PawnController
{
    //=-----------------=
    // Public Variables
    //=-----------------=


    //=-----------------=
    // Private Variables
    //=-----------------=
    //public static Vector2 movementDirection;
    public static float sprintingSpeedMultiplier = 1.25f;
    private static readonly int MoveX = Animator.StringToHash("MoveX");
    private static readonly int MoveY = Animator.StringToHash("MoveY");
    private static readonly int LastX = Animator.StringToHash("LastX");
    private static readonly int LastY = Animator.StringToHash("LastY");
    //public static Vector2 _pawn.currentState.faceDirection;
    //public static bool invulnerable;


    //=-----------------=
    // Reference Variables
    //=-----------------=
    private GameInstance gameInstance;
    public InputActions.TopDown2DActions topDown2DActions;
    private Rigidbody2D pawnRigidbody2D;
    private Animator animator;
    private Pawn pawn;
    private Pawn_Inventory pawnInventory;
    [SerializeField] private GameObject interactionPrefab;


    //=-----------------=
    // Mono Functions
    //=-----------------=
    public override void PawnAwake(Pawn _pawn)
    {
        gameInstance = FindObjectOfType<GameInstance>();
        topDown2DActions = new InputActions().TopDown2D;
        topDown2DActions.Enable();
        GetReferences(_pawn);
    }
    
    public override void PawnUpdate(Pawn _pawn)
    {
        //if (!_pawn.isPossessed) return; // I guess we ignore this in the report of the Framework?
        if (topDown2DActions.Pause.WasPressedThisFrame()) gameInstance.UI_ShowPause();
        if (topDown2DActions.Menu.WasPressedThisFrame()) gameInstance.UI_ShowInventory();
        if (topDown2DActions.Interact.WasPressedThisFrame() && pawn.isNearInteractable) Interact(_pawn);
        if (_pawn.isPaused) return;
        
        // Switch between walk speed and sprint speed
        if (topDown2DActions.Action.IsPressed())
        {
            _pawn.currentState.movementSpeed = 10;
        }
        else
        {
            _pawn.currentState.movementSpeed = 5; 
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
        animator.runtimeAnimatorController = _pawn.currentState.animator;
        pawn = _pawn;
        pawnInventory = _pawn.GetComponent<Pawn_Inventory>();
        _pawn.currentState = _pawn.defaultState.data;
        _pawn.OnPawnHeal += OnPawnHeal;
        _pawn.OnPawnHurt += OnPawnHurt;
        _pawn.OnPawnDeath += OnPawnDeath;
    }
    
    private void UpdateMovement(Pawn _pawn, Vector2 _movement)
    {
        // Update object position
        var position = pawn.transform.position;
        if (pawnRigidbody2D)
        {
            pawnRigidbody2D.MovePosition(position + new Vector3(
                _movement.x, 
                _movement.y, 
                position.z) * (pawn.currentState.movementSpeed * Time.fixedDeltaTime));
        }

        pawn.faceDirection = GetFaceDirection(_pawn, -90);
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
            _pawn.currentState.faceDirection = _movement; 
        }
        animator.SetFloat(LastX, _pawn.currentState.faceDirection.x);
        animator.SetFloat(LastY, _pawn.currentState.faceDirection.y);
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
        var directionalRotation = _pawn.currentState.faceDirection.y switch
        {
            1 => 0,
            -1 => 180,
            _ => _pawn.currentState.faceDirection.x switch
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
    public Quaternion GetFaceDirection(Pawn _pawn)
    {
        // Calculate the angle based on the _pawn.currentState.faceDirection vector
        float angle = Mathf.Atan2(_pawn.currentState.faceDirection.y, _pawn.currentState.faceDirection.x) * Mathf.Rad2Deg;
    
        // Create a Quaternion representing the rotation
        Quaternion rotation = Quaternion.Euler(new Vector3(0, 0, angle));

        return rotation;
    }

    public Quaternion GetFaceDirection(Pawn _pawn, int zRotationOffset)
    {
        // Calculate the angle based on the _pawn.currentState.faceDirection vector
        float angle = Mathf.Atan2(_pawn.currentState.faceDirection.y, _pawn.currentState.faceDirection.x) * Mathf.Rad2Deg;
    
        // Create a Quaternion representing the rotation
        Quaternion rotation = Quaternion.Euler(new Vector3(0, 0, angle+zRotationOffset));

        return rotation;
    }
}
