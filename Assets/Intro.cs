using UnityEngine;

public class Intro : MonoBehaviour
{

    public void OnChangeScene(int sceneIndex)
    {
        EventManager.TriggerEvent<int>(Events.Game.k_OnChangeScene, sceneIndex);
    }

}
