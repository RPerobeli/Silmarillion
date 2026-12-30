using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NPC1 : Assets.Scripts.Interfaces.CharacterController, IInteractable
{
    [SerializeField] private string _charName;
    [SerializeField] private int _maxDialogVariation = 1;

    private void Start()
    {
        Animator = GetComponent<Animator>();
    }

    public void Interact()
    {
        LookAtPlayer();
        if (_maxDialogVariation >1)
        {
            int valor = Random.Range(minInclusive:1, maxExclusive:_maxDialogVariation+1);
            StartCoroutine(DialogManager.Instance.ShowDialog($"{_charName}.{valor}"));
        }
        else
        {
            StartCoroutine(DialogManager.Instance.ShowDialog($"{_charName}"));
        }
    }
}
