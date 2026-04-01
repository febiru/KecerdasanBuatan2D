using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Boss : MonoBehaviour, Enemy
{
    public int damage = 70;

    public void Attack()
    {
        Debug.Log("Boss unleashes a powerful attack dealing " + damage + " damage!");
    }

    public void TakeDamage()
    {
        Debug.Log("Boss takes damage!");
    }
}
