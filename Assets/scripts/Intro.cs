using TMPro;
using UnityEngine;
using UnityEngine.Events;

public class Intro : MonoBehaviour
{
    public CutSceneDialogue intro;
    public TextMeshProUGUI mesh;
    public GameObject scene;

    public CutSceneDialogue itemList;

    private UnityAction onComplete;

    public int index = 0;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    public void PlayIntro(UnityAction onComplete)
    {
        scene.SetActive(true);
        this.onComplete = onComplete;
        Dialogue.Get().SetDialogueBox(mesh);
        Dialogue.Get().SetText(intro.textList[index], 0.08f, NextLine);
    }

    private void NextLine()
    {
        index++;
        if(index > intro.textList.Count)
        {
            scene.SetActive(false);
            onComplete.Invoke();
        }
        else if(index == intro.textList.Count)
        {
            Dialogue.Get().SetText("Today it's " + itemList.textList[Random.Range(0, itemList.textList.Count)], 0.08f, NextLine);
        }
        else
        {
            Dialogue.Get().SetText(intro.textList[index], 0.08f, NextLine);
        }
    }
}
