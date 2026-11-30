using UnityEngine;

public class Game : MonoBehaviour
{
    public UI UI;
    public static bool IsGameStarted = false;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        UI.ShowStartScreen();
        
        // Not in the video, but added because if you try to run the game multiple times,
        // you could previously start dropping balls with the start screen still up.
        // This is because isGameStarted is declared and initialized as false the FIRST TIME the game runs,
        // but afterward, it only stays as true from the OnStartButtonClicked() method and never resets to false.
        IsGameStarted = false;
    }

    public void OnStartButtonClicked()
    {
        UI.HideStartScreen();
        UI.ShowGuiScreen();
        IsGameStarted = true;
    }

    public static bool IsGameNotStarted()
    {
        return !IsGameStarted;
    }
}
