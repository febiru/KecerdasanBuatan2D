using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Warrior : Karakter
{
    private void Start()
    {
        className = "Warrior";
        health = 120;
        Damage = 25;
    }

    public override void Attack()
    {
        Debug.Log("Warrior attacks with a sword dealing " + Damage + " damage!");
    }
}
