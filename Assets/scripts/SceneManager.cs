using UnityEngine;

public class SceneManager : MonoBehaviour
{
    public GameObject winScene;

    public void ShowWinDay()
    {
        winScene.SetActive(true);
        //StartCoroutine
    }
}
