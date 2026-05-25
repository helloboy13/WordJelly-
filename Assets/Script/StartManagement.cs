using UnityEngine;

public class StartManagement : MonoBehaviour
{
    public GameObject Part1;
    public GameObject Part2;
    public GameObject Game;
    public GameObject Win;
    public WordleLogic wl;

    public void playAsGuest()
    {
        Part1.SetActive(false);
        Part2.SetActive(true);
    }
    public void backToLogin()
    {
        Part1.SetActive(true);
        Part2.SetActive(false);
    }
    public void playGame()
    {
        Part2.SetActive(false);
        Game.SetActive(true);
    }
    public void backToMenu()
    {
        Game.SetActive(false);
        wl.reset();
        Part2.SetActive(true);
    }
    public void win()
    {
        Win.SetActive(false);
        Part2.SetActive(true);
    }

    public void declareWin()
    {
        Game.SetActive(false);
        Win.SetActive(true);
    }
}
