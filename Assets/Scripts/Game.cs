using UnityEngine;

public class Game : MonoBehaviour
{
    private static bool isGameStarted = false;
    public UI UI;
    
    void Start()
    {
        UI.ShowStartScreen();
    }

    public void OnStartButtonClicked()
    {
        UI.HideStartScreen();
        isGameStarted = true;
    }

    public static bool IsGameStarted()
    {
        return isGameStarted;
    }

    public static bool IsGameNotStarted()
    {
        return !isGameStarted;
    }
}
