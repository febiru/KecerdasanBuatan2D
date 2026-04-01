using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Zombie : MonoBehaviour, Enemy
{
    public int damage = 10;

    public void Attack()
    {
        Debug.Log("Zombie attacks dealing " + damage + " damage!");
    }

    public void TakeDamage()
    {
        Debug.Log("Zombie takes damage!");
    }
}
