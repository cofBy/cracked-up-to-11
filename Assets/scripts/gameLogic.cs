using UnityEngine;
using UnityEngine.SceneManagement;

public class gameLogic : MonoBehaviour
{
    public player player;
    [Header("winning")]
    public GameObject winningPanel;

    void Update()
    {
        int breakablesAmount = transform.childCount;
        bool won = breakablesAmount <= 0;

        winningPanel.SetActive(won);
        player.controller.enabled = !won;
        player.enabled = !won;
    }

    public void rsetart()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void maneMenu()
    {
        SceneManager.LoadScene(0);
    }
}
