using UnityEngine;
using UnityEngine.Events;

public class SceneManager : MonoBehaviour
{
    public GameObject winScene;
    public Intro intro;

    public void ShowWinDay()
    {
        winScene.SetActive(true);
        //StartCoroutine
    }

    private void Start()
    {
        intro.PlayIntro(IntroEnded);
    }

    private void IntroEnded()
    {
        
    }
}
