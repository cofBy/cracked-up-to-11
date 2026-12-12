using UnityEngine;
using UnityEngine.SceneManagement;

public class gameLogic : MonoBehaviour
{
    public player player;
    [Header("winning")]
    public GameObject winningPanel;
    public breakable[] breakables;
    bool wasWinning;

    [Header("losing")]
    public GameObject lostPanel;
    bool wasLosing;

    void Awake()
    {
        breakables = new breakable[transform.childCount];
        for (int i = 0; i < transform.childCount; i++)
        {
            Transform child = transform.GetChild(i);
            breakables[i] = child.GetComponent<breakable>();
            child.GetComponent<breakable>().player = player;
        }
    }
    void Update()
    {
        int breakablesAmount = transform.childCount;
        bool won = breakablesAmount <= 0;

        winningPanel.SetActive(won);

        bool lost = false;
        if (lostPanel != null)
        {
            lost = player.movementSpeed == 0 && won == false && player.isMoving == 1.0f;
            lostPanel.SetActive(lost);
        }

        if (lost && wasLosing == false)
        {
            FEEL.PlaySound("lose");
        }
        wasLosing = lost;

        if (won && wasWinning == false)
        {
            FEEL.PlaySound("winning");
        }
        wasWinning = won;

        player.controller.enabled = !(won || lost);
        player.enabled = !(won || lost);

        if (Input.GetKeyDown(KeyCode.R)) rsetart();
    }

    public void rsetart()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void maneMenu()
    {
        SceneManager.LoadScene(0);
    }

    public void next()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
    }
}
