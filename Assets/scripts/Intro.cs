using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class Intro : MonoBehaviour
{
    public CutSceneDialogue intro;
    public TextMeshProUGUI mesh;
    public GameObject scene;

    public CutSceneDialogue itemList;

    private UnityAction onComplete;
    public float charSpeed = 0.08f;

    public bool skipIntro = false;

    public RectTransform bodyRectMask;

    public int index = 0;

    public void PlayIntro(UnityAction onComplete)
    {
        scene.SetActive(true);
        this.onComplete = onComplete;
        Dialogue.Get().SetDialogueBox(mesh);
        Dialogue.Get().SetText(intro.textList[index], charSpeed, NextLine);
    }

    public void NextLine()
    {
        if (skipIntro)
        {
            index = 6;
            skipIntro = false;
        }
        else index++;
        if(index > intro.textList.Count)
        {
            onComplete.Invoke();
        }
        else if(index == intro.textList.Count)
        {
            bodyRectMask.gameObject.SetActive(false);
            scene.SetActive(true);
            Dialogue.Get().SetDialogueBox(mesh);
            Dialogue.Get().SetText("this body needs something else everyday.", charSpeed, NextLine);
        }
        else
        {
            Dialogue.Get().SetText(intro.textList[index], charSpeed, NextLine);
        }

        if(index == 2)
        {
            bodyRectMask.sizeDelta = new Vector2(384, 512);
        }
    }
}
