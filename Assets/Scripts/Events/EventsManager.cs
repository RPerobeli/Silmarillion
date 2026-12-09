using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class EventsManager : MonoBehaviour
{
    public GoTirionBoundaries GoTirionBoundaries;
    public EnterFeanorForge EnterFeanorForge;
    private void Start()
    {
        if (GoTirionBoundaries is not null)
        {
            GoTirionBoundaries.OnTriggerLoadScene += () => LoadScene("ArredoresTirionLeste");

        }

        if (EnterFeanorForge is not null)
        {
            EnterFeanorForge.OnTriggerLoadScene += () => LoadScene("FeanorForge");

        }
    }

    private void LoadScene(string sceneTag)
    {
        SceneManager.LoadSceneAsync(sceneTag);
    }
}
