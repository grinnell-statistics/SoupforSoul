using UnityEngine;

public class SceneLoader : MonoBehaviour
{
    public void OpenDailyPrep()
    {
        Loader.Load(Loader.Scene.DailyPrepScene);
    }

    public void StartGame()
    {
        Loader.Load(Loader.Scene.CafeDemo_Design);
    }
}