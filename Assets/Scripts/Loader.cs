using UnityEngine.SceneManagement;

public static class Loader
{
    public enum Scene
    {
        MainMenuScene,
        CafeDemo_Design,
        LoadingScene,
        DailyPrepScene,
        CafeSummary,
        EndingScene
    }

    private static Scene targetScene;

    public static void Load(Scene destination)
    {
        targetScene = destination;
        SceneManager.LoadScene(Scene.LoadingScene.ToString());
    }

    public static void LoaderCallback()
    {
        SceneManager.LoadScene(targetScene.ToString());
    }
}