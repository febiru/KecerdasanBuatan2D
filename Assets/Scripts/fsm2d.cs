using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class fsm2d : MonoBehaviour
{
    public enum State
    {
        Idle,
        Chase,
        Attack
    }

    public State currentState;
    public float chaseDistance = 3f;
    public float attackDistance = 2f;
    public Transform player;
    public float speed = 3f;

    // Update is called once per frame
    void Update()
    {
        float distance = Vector3.Distance(transform.position, player.position);

        switch (currentState)
        {
            case State.Idle:
                if (distance < chaseDistance)
                {
                    currentState = State.Chase;
                } break;
            
            case State.Chase:
                transform.position = Vector2.MoveTowards(transform.position, player.position, speed * Time.deltaTime);
                if (distance < attackDistance)
                {
                    currentState = State.Attack;
                } break;

            case State.Attack:
                Debug.Log("Enemy attacking the player!");
                if (distance > attackDistance)
                {
                    currentState = State.Chase;
                } break;
        }
    }
}
