//===================== (Neverway 2024) Written by Liz M. =====================
//
// Purpose:
// Notes:
//
//=============================================================================

using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Pawn : MonoBehaviour
{
    //=-----------------=
    // Public Variables
    //=-----------------=
    public PawnController currentController;
    public CharacterData defaultState;
    public CharacterState currentState;
    public string defaultStateId; // Used to store what character this entity was supposed to be in the level editor

    public bool isPossessed;
    public bool isPaused;
    public bool wasPaused; // used to restore a paused state when all pawns isPaused state is modified by the game instance
    public bool isInvulnerable;
    public bool isDead;
    public bool isNearInteractable; // Imported from old system

    public event Action OnPawnHurt;
    public event Action OnPawnHeal;
    public event Action OnPawnDeath;
    
    [Tooltip("The collision layers that will be checked when testing if the entity is grounded")]
    [SerializeField] private LayerMask groundMask;


    //=-----------------=
    // Private Variables
    //=-----------------=


    //=-----------------=
    // Reference Variables
    //=-----------------=
    private GameInstance gameInstance;
    public Vector2 faceDirection; // Imported from old system
    public Quaternion faceRotation; // Imported from old system


    //=-----------------=
    // Mono Functions
    //=-----------------=
    private void Awake()
    {
        if (defaultStateId != "")
        {
            SetPawnDefaultState(gameInstance.GetComponent<ProjectData>().GetCharacterFromMemory(defaultStateId));
        }
        PassCharacterDataToCurrentState();
        currentController.PawnAwake(this);
    }

    private void Update()
    {
        gameInstance = FindObjectOfType<GameInstance>();
        CheckCameraState();
        if (isDead) return;
        currentController.PawnUpdate(this);
    }

    private void FixedUpdate()
    {
        if (isDead) return;
        currentController.PawnFixedUpdate(this);
    }
    

    //=-----------------=
    // Internal Functions
    //=-----------------=
    private void CheckCameraState()
    {
        var viewCamera = GetComponentInChildren<Camera>(true);
        if (IsPlayerControlled() && viewCamera)
        {
            viewCamera.gameObject.SetActive(true);
        }
        else if (viewCamera)
        {
            viewCamera.gameObject.SetActive(false);
        }
    }

    private IEnumerator InvulnerabilityCooldown()
    {
        isInvulnerable = true;
        yield return new WaitForSeconds(1);
        isInvulnerable = false;
    }
    
    // ------------------------------------------------------------------
    // MODIFY ME TO MATCH YOUR CharacterState & CharacterData CLASSES!!!
    // ------------------------------------------------------------------
    private void PassCharacterDataToCurrentState()
    {
        if (defaultState.defaultController is null)
        {
            Debug.LogWarning($"{defaultState.name} state is missing a default controller! Please assign one or the game may become unstable!");
        }
        else
        {
            currentController = defaultState.defaultController;
        }
        currentState.characterName = defaultState.actorName;
        currentState.health = defaultState.health;
        currentState.movementSpeed = defaultState.movementSpeed;
        currentState.team = defaultState.team;
        currentState.animationController = defaultState.animationController;
        if (GetComponent<Animator>()) GetComponent<Animator>().runtimeAnimatorController = currentState.animationController;
        currentState.characterSounds = defaultState.characterSounds;
        // Add project specific variables below this line!
        currentState.sprintSpeedMultiplier = defaultState.sprintSpeedMultiplier;
    }
    // ------------------------------------------------------------------


    //=-----------------=
    // External Functions
    //=-----------------=
    public bool IsPlayerControlled()
    {
        if (!gameInstance) gameInstance = FindObjectOfType<GameInstance>();
        return gameInstance.PlayerControllerClasses.Contains(currentController);
    }

    public bool IsGrounded3D()
    {
        return Physics.CheckSphere(transform.position - new Vector3(0, 0, 0), 0.4f, groundMask);
    }
    
    public void Move(Vector3 _movement, string _mode)
    {
        if (_mode == "translate") transform.Translate(_movement * (
            currentState.movementSpeed * Time.deltaTime));
    }
    
    public void Move(Vector3 _movement, string _mode, float _movementSpeed)
    {
        if (_mode == "translate") transform.Translate(_movement * (_movementSpeed * Time.deltaTime));
    }
    
    public void ModifyHealth(float _value)
    {
        if (isInvulnerable) return;
        StartCoroutine(InvulnerabilityCooldown());
        switch (_value)
        {
            case > 0:
                OnPawnHeal?.Invoke();
                isDead = false;
                if (currentState.characterSounds.heal) GetComponent<AudioSource_PitchVarienceModulator>().PlaySound(currentState.characterSounds.heal);
                break;
            case < 0:
                if (isDead) return;
                OnPawnHurt?.Invoke();
                if (currentState.characterSounds.hurt) GetComponent<AudioSource_PitchVarienceModulator>().PlaySound(currentState.characterSounds.hurt);
                break;
        }

        if (currentState.health + _value <= 0)
        {
            if (isDead) return;
            GetComponent<AudioSource_PitchVarienceModulator>().PlaySound(currentState.characterSounds.death);
            OnPawnDeath?.Invoke();
            isDead = true;
        }

        if (currentState.health + _value > currentState.health) currentState.health = defaultState.health;
        else if (currentState.health + _value < 0) currentState.health = 0;
        else currentState.health += _value;
    }

    public void Kill()
    {
        // Instantly sets the pawns health to zero, firing its onDeath event
    }

    public void SetPawnDefaultState(CharacterData _playerState)
    {
        // Sets the type of character
        defaultState = _playerState;
        defaultStateId = _playerState.id;
        PassCharacterDataToCurrentState();
    }

    //=-----------------=
    // Protected Pawn Functions
    //=-----------------=
    [Tooltip("Returns a list of objects within range of the character's vision")]
    protected List<GameObject> Look()
    {
        var seenObjects = new List<GameObject>();
        return seenObjects;
    }
    /*
    protected List<GameObject> Listen()
    {
        
    }
    
    protected List<GameObject> Smell()
    {
        
    }*/
}
