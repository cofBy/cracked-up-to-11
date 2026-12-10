using UnityEngine;
using UnityEngine.SceneManagement;

public class maneMenu : MonoBehaviour
{
    public GameObject levelsParent;
    public void play(int level)
    {
        SceneManager.LoadScene(level + 1);
    }

    public void levelSelect()
    {
        levelsParent.SetActive(true);
    }

    public void tutorial()
    {
        SceneManager.LoadScene(1);
    }
}
