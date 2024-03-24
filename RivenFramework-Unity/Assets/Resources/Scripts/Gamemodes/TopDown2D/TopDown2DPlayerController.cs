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
    public Vector2 movementDirection;
    public float sprintingSpeedMultiplier = 1.25f;
    private static readonly int MoveX = Animator.StringToHash("MoveX");
    private static readonly int MoveY = Animator.StringToHash("MoveY");
    private static readonly int LastX = Animator.StringToHash("LastX");
    private static readonly int LastY = Animator.StringToHash("LastY");
    public Vector2 facingDirection;
    public bool invulnerable;


    //=-----------------=
    // Reference Variables
    //=-----------------=
    private GameInstance gameInstance;
    public InputActions.TopDown2DActions topdown2DActions;
    private Rigidbody2D entityRigidbody2D;
    private Animator animator;
    private Pawn entity;
    private Pawn_Inventory entityInventory;
    [SerializeField] private GameObject interactionPrefab;


    //=-----------------=
    // Mono Functions
    //=-----------------=
    public override void PawnAwake(Pawn _pawn)
    {
        gameInstance = FindObjectOfType<GameInstance>();
        topdown2DActions = new InputActions().TopDown2D;
        topdown2DActions.Enable();
        GetReferences(_pawn);
    }
    
    public override void PawnUpdate(Pawn _pawn)
    {
        //if (!_pawn.isPossessed) return; // I guess we ignore this in the report of the Framework?
        if (topdown2DActions.Pause.WasPressedThisFrame()) gameInstance.UI_ShowPause();
        if (topdown2DActions.Menu.WasPressedThisFrame()) gameInstance.UI_ShowInventory();
        if (topdown2DActions.Interact.WasPressedThisFrame() && entity.isNearInteractable) Interact();
        if (_pawn.isPaused) return;
        
        // Switch between walk speed and sprint speed
        _pawn.currentState.movementSpeed = topdown2DActions.Action.IsPressed() ? _pawn.currentState.movementSpeed*sprintingSpeedMultiplier : _pawn.defaultState.data.movementSpeed; 
        
        // Cycle Actions
        if (entityInventory)
        {
            if (topdown2DActions.L1.WasPressedThisFrame())
                entityInventory.CycleAction(-1);
            else if (topdown2DActions.R1.WasPressedThisFrame())
                entityInventory.CycleAction(1);
            if (topdown2DActions.Interact.WasPressedThisFrame())
                entityInventory.UseItem();
        }
        movementDirection = topdown2DActions.Move.ReadValue<Vector2>();
    }

    public override void PawnFixedUpdate(Pawn _pawn)
    {
        if (!_pawn.isPossessed) return;
        if (_pawn.isPaused) return;
        UpdateMovement();
        UpdateAnimator();
    }

    
    //=-----------------=
    // Internal Functions
    //=-----------------=
    private void GetReferences(Pawn _pawn)
    {
        entityRigidbody2D = _pawn.GetComponent<Rigidbody2D>();
        animator = _pawn.GetComponent<Animator>();
        entity = _pawn;
        entityInventory = _pawn.GetComponent<Pawn_Inventory>();
        _pawn.currentState = _pawn.defaultState.data;
        _pawn.OnPawnHeal += OnPawnHeal;
        _pawn.OnPawnHurt += OnPawnHurt;
        _pawn.OnPawnDeath += OnPawnDeath;
    }
    
    private void UpdateMovement()
    {
        // Update object position
        var position = entity.transform.position;
        if (entityRigidbody2D)
        {
            entityRigidbody2D.MovePosition(position + new Vector3(
                movementDirection.x, 
                movementDirection.y, 
                position.z) * (entity.currentState.movementSpeed * Time.fixedDeltaTime));
        }

        entity.faceDirection = GetFaceDirection(-90);
    }
    
    private void UpdateAnimator()
    {
        if (!animator || !animator.enabled) return;
        // Set Animator Moving Direction
        animator.SetFloat(MoveX, movementDirection.x);
        animator.SetFloat(MoveY, movementDirection.y);
        // Set Animator Idling Direction
        if (movementDirection.x != 0 || movementDirection.y != 0) { facingDirection = movementDirection; }
        animator.SetFloat(LastX, facingDirection.x);
        animator.SetFloat(LastY, facingDirection.y);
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

    private void Interact()
    {
        // Get interaction direction
        var directionalRotation = facingDirection.y switch
        {
            1 => 0,
            -1 => 180,
            _ => facingDirection.x switch
            {
                1 => -90,
                -1 => 90,
                _ => 0
            }
        };
    
        // Create interaction trigger
        var interactionTrigger = Instantiate(interactionPrefab, entity.transform.position, Quaternion.Euler(0, 0, directionalRotation));
        interactionTrigger.GetComponent<Trigger2D_Interaction>().targetPawn = entity;
        interactionTrigger.GetComponent<Object_DepthAssigner>().depthLayer = entity.GetComponent<Object_DepthAssigner>().depthLayer;
        Destroy(interactionTrigger, 0.15f);
    }


    //=-----------------=
    // External Functions
    //=-----------------=
    public Quaternion GetFaceDirection()
    {
        // Calculate the angle based on the facingDirection vector
        float angle = Mathf.Atan2(facingDirection.y, facingDirection.x) * Mathf.Rad2Deg;
    
        // Create a Quaternion representing the rotation
        Quaternion rotation = Quaternion.Euler(new Vector3(0, 0, angle));

        return rotation;
    }

    public Quaternion GetFaceDirection(int zRotationOffset)
    {
        // Calculate the angle based on the facingDirection vector
        float angle = Mathf.Atan2(facingDirection.y, facingDirection.x) * Mathf.Rad2Deg;
    
        // Create a Quaternion representing the rotation
        Quaternion rotation = Quaternion.Euler(new Vector3(0, 0, angle+zRotationOffset));

        return rotation;
    }
}
