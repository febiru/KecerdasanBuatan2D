using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Turret : MonoBehaviour, Enemy
{
    public int damage = 20;

    public void Attack()
    {
        Debug.Log("Turret fires dealing " + damage + " damage!");
    }

    public void TakeDamage()
    {
        Debug.Log("Turret takes damage!");
    }
}
