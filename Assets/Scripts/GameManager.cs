using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : SingletonPersistent<GameManager>
{

    private void Start()
    {
        EventManager.StartListening<int>(Events.Game.k_OnChangeScene, OnChangeScene);
    }

    private void OnDestroy()
    {
        EventManager.StopListening<int>(Events.Game.k_OnChangeScene, OnChangeScene);
    }

    private void OnChangeScene(int obj)
    {
        switch(obj)
        {
            case 0:
                GotoIntro();
                break;
            case 1:
                GotoSorting();
                break;
            case 2:
                GotoSearching();
                break;
            case 3:
                GotoStackQueue();
                break;
            default:
                break;
        }
    }

    public void OnChangeSceneButton(int sceneIndex)
    {
        EventManager.TriggerEvent<int>(Events.Game.k_OnChangeScene, sceneIndex);
    }

    public void GotoSorting()
    {
        SceneManager.LoadScene("Sorting");
    }

    public void GotoSearching()
    {
        SceneManager.LoadScene("Searching");
    }
    public void GotoStackQueue()
    {
        SceneManager.LoadScene("StackQueue");
    }
    public void GotoIntro()
    {
        SceneManager.LoadScene("Intro");
    }

    public void QuiteGame()
    {
        Application.Quit();
    }
}
