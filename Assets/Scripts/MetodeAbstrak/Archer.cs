using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Archer : Karakter
{
    private void Start()
    {
        className = "Archer";
        health = 100;
        Damage = 50;
    }

    public override void Attack()
    {
        Debug.Log("Archer shoots an arrow dealing " + Damage + " damage!");
    }
}
