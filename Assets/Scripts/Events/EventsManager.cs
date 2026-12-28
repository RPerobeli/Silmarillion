using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

using UnityEngine;
using UnityEngine.SceneManagement;

public class EventsManager : MonoBehaviour
{
    public GoTirionBoundaries GoTirionBoundaries;
    public EnterFeanorForge EnterFeanorForge;

    private void OnEnable()
    {
        if (GoTirionBoundaries != null)
            GoTirionBoundaries.OnTriggerLoadScene += HandleGoTirion;

        if (EnterFeanorForge != null)
            EnterFeanorForge.OnTriggerLoadScene += HandleEnterFeanorForge;
    }

    private void OnDisable()
    {
        if (GoTirionBoundaries != null)
            GoTirionBoundaries.OnTriggerLoadScene -= HandleGoTirion;

        if (EnterFeanorForge != null)
            EnterFeanorForge.OnTriggerLoadScene -= HandleEnterFeanorForge;
    }

    private void HandleGoTirion() => LoadScene("ArredoresTirionLeste");
    private void HandleEnterFeanorForge() => LoadScene("Scenes/FeanorForge");

    private void LoadScene(string sceneNameOrPath)
    {
        SceneManager.LoadSceneAsync(sceneNameOrPath);
    }
}
