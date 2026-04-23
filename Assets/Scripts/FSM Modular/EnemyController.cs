using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyController : MonoBehaviour
{
    public StateSO currentState;

    public Transform player;
    public float speed = 2f;
    public float chaseRange = 5f;
    public float attackRange = 1f;
    // Start is called before the first frame update
    void Start()
    {
        if (currentState != null){
            currentState.Enter(this);
        }
    }

    // Update is called once per frame
    void Update()
    {
        if(currentState != null){
            Debug.Log("State:" + currentState.name);
            currentState.Execute(this);
        }
    }

    public void ChangeState(StateSO newState)
    {
        if (currentState != null)
            currentState.Exit(this);

        currentState = newState;

        if (currentState != null)
            currentState.Enter(this);
    }

    public float DistanceToPlayer()
    {
        if(player == null) return Mathf.Infinity;
        return Vector2.Distance(transform.position, player.position);
    }
}
