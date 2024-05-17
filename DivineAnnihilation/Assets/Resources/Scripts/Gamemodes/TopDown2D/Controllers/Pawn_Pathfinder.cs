//===================== (Neverway 2024) Written by Liz M. =====================
//
// Purpose:
// Notes:
//
//=============================================================================

using System.Collections;
using System.Collections.Generic;
using Pathfinding;
using UnityEngine;

public class Pawn_Pathfinder : MonoBehaviour
{
    //=-----------------=
    // Public Variables
    //=-----------------=
    [Tooltip("Where the pawn wants to be (Like beside a party member or in front of an enemy)")]
    public Transform targetPoint;
    [Tooltip("Calculated in fixed update, the current direction the pawn wants to travel")]
    public Vector2 movement;
    [Tooltip("How close the pawn wants to be to it's target")]
    public float stoppingDistance = 1.5f;
    
    public bool following;


    //=-----------------=
    // Private Variables
    //=-----------------=
    public float nextWaypointDistance = 3f;
    public Path path;
    public int currentWaypoint = 0;
    public bool reachedEndOfPath = false;


    //=-----------------=
    // Reference Variables
    //=-----------------=
    private Rigidbody2D pawnRigidbody2D;
    private Seeker seeker;


    //=-----------------=
    // Mono Functions
    //=-----------------=
    private void Start()
    {
        pawnRigidbody2D = GetComponent<Rigidbody2D>();
        seeker = GetComponent<Seeker>();
        
        InvokeRepeating(nameof(UpdatePath), 0f, 0.5f);
    }

    private void FixedUpdate()
    {
        if (!following || InRangeOfTarget() || path is null)
        {
            CancelPath();
            movement = new Vector2(0,0);
            return;
        }
        
        UpdatePathingWaypoints();

        
        // Avoid possible null exceptions
        if (path != null && currentWaypoint < path.vectorPath.Count)
        {
            // Update desired movement direction along path
            movement = ((Vector2)path.vectorPath[currentWaypoint] - pawnRigidbody2D.position).normalized;
        }
    }

    
    //=-----------------=
    // Internal Functions
    //=-----------------=
    private void OnPathComplete(Path _path)
    {
        if (!_path.error)
        {
            path = _path;
            currentWaypoint = 0;
        }
    }

    private void UpdatePathingWaypoints()
    {
        if (currentWaypoint < path.vectorPath.Count)
        {
            reachedEndOfPath = false;
        }
        else
        {
            reachedEndOfPath = true;
            return;
        }


        float distance = Vector2.Distance(pawnRigidbody2D.position, path.vectorPath[currentWaypoint]);
        if (distance < nextWaypointDistance)
        {
            currentWaypoint++;
        }
    }

    private bool InRangeOfTarget()
    {
        return Vector2.Distance(transform.position, targetPoint.position) <= stoppingDistance;
    }


    //=-----------------=
    // External Functions
    //=-----------------=
    public void UpdatePath()
    {
        if (!following) return;
        if (!targetPoint) return;
        if (seeker.IsDone()) seeker.StartPath(pawnRigidbody2D.position, targetPoint.position, OnPathComplete);
    }
    
    
    public void CancelPath()
    {
        path = null;
        currentWaypoint = 0;
        reachedEndOfPath = true;
    }
}
