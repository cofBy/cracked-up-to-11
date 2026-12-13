using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class cutScene : MonoBehaviour
{
    int sceneIndex = 0;
    float oldinput;
    public RectTransform cutSceneParent;
    public GameObject buttons;
    float trans;
    public float transDuration;
    public AnimationCurve transCurve;
    [Header("scenes")]
    public Sprite[] scenes;
    public Image cutScenes;

    [Header("text")]
    public String[] text;
    public TextMeshProUGUI desc;

    void Update()
    {
        if (Input.GetAxisRaw("Horizontal") != oldinput)
        {
            changeScene((int)Input.GetAxisRaw("Horizontal"));
        }
        oldinput = Input.GetAxisRaw("Horizontal");

        if (sceneIndex == 4)
        {
            StartCoroutine(startGame());
        }

        sceneIndex = Mathf.Clamp(sceneIndex, 0, scenes.Length - 1);
        cutScenes.sprite = scenes[sceneIndex];
        desc.text        =   text[sceneIndex];
    }

    IEnumerator startGame()
    {
        buttons.SetActive(true);
        trans = 0.0f;
        while (trans < 1)
        {
            trans += Time.deltaTime / transDuration;
            cutSceneParent.localPosition = Vector3.Lerp(Vector3.zero, new Vector3(0.0f, 2735.0f, 0.0f), transCurve.Evaluate(trans));
            cutSceneParent.localScale = Vector3.one * Mathf.Lerp(1.0f, 5.0f, transCurve.Evaluate(trans));
            yield return null;
        }
    }

    public void changeScene(int change)
    {
        sceneIndex += change;
    }
}
