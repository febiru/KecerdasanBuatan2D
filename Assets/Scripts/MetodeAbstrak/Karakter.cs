using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class Karakter : MonoBehaviour
{
    public string className;
    public int health;
    public int Damage;

    public abstract void Attack();

    public void ShowInfo()
    {
        Debug.Log($"Class: {className}, Health: {health}, Damage: {Damage}");
    }
}
