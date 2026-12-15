using UnityEngine;

public class GameSceneController : MonoBehaviour
{
    private void Start()
    {
        LevelConfig currentLevel =
            LevelManager.Instance.getCurrentLevel();

        Debug.Log("Time limit: " + currentLevel.timeLimit);
    }
}