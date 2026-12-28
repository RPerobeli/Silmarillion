using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnterFeanorForge : MonoBehaviour
{
    public event Action OnTriggerLoadScene;
    private bool _triggered;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (_triggered || !collision.CompareTag("Player")) return;

        _triggered = true;
        OnTriggerLoadScene?.Invoke();
        Debug.Log("Jogador entrou na área de trigger!");
    }
}