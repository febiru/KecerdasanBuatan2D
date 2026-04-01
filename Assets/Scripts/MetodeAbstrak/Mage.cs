using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Mage : Karakter
{
    private void Start()
    {
        className = "Mage";
        health = 80;
        Damage = 70;
    }

    public override void Attack()
    {
        Debug.Log("Mage casts a Blasts dealing " + Damage + " damage!");
    }
}
