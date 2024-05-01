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
    public Transform targetPoint;
    public float speed = 3;
    public Vector2 movement;


    //=-----------------=
    // Private Variables
    //=-----------------=
    private float nextWaypointDistance = 3f;
    private Path path;
    private int currentWaypoint = 0;
    private bool reachedEndOfPath = false;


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

    }

    private void FixedUpdate()
    {
        if (path is null) return;
        if (currentWaypoint >= path.vectorPath.Count)
        {
            reachedEndOfPath = true;
            return;
        }
        else
        {
            reachedEndOfPath = false;
        }

        movement = ((Vector2)path.vectorPath[currentWaypoint] - pawnRigidbody2D.position).normalized;
        //Vector2 force = movement * (speed * Time.deltaTime);
        
        //pawnRigidbody2D.AddForce(force);

        float distance = Vector2.Distance(pawnRigidbody2D.position, path.vectorPath[currentWaypoint]);
        if (distance < nextWaypointDistance)
        {
            currentWaypoint++;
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


    //=-----------------=
    // External Functions
    //=-----------------=
    public void UpdatePath()
    {
        if (targetPoint)
        {
            if (seeker.IsDone()) seeker.StartPath(pawnRigidbody2D.position, targetPoint.position, OnPathComplete);
        }
    }
    
    public void CancelPath()
    {
        path = null;
        currentWaypoint = 0;
        reachedEndOfPath = true;
    }
}
