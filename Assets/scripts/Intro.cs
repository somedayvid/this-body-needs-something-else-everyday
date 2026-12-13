using System.Collections.Generic;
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
    private float charSpeed = 0.1f;

    public bool skipIntro = false;

    public RectTransform bodyRectMask;

    public RectTransform outlineImages;

    public int index = 0;

    public void PlayIntro(UnityAction onComplete)
    {
        scene.SetActive(true);
        this.onComplete = onComplete;
        Dialogue.Get().SetDialogueBox(mesh);
        Dialogue.Get().SetText(intro.textList[index], charSpeed, NextLine);
    }

    public void ToggleMesh(bool ol)
    {
        scene.SetActive(ol);
    }

    public void NextLine()
    {
        if (skipIntro)
        {
            index = 9;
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
            ClearMesh();
            Dialogue.Get().SetText("this body needs something else everyday.", charSpeed, NextLine);
        }
        else if(index == 4)
        {
            Dialogue.Get().SetText(intro.textList[index], charSpeed, TutorialStart);
        }
        else
        {
            Dialogue.Get().SetText(intro.textList[index], charSpeed, NextLine);
        }


        if (index == 2)
        {
            bodyRectMask.sizeDelta = new Vector2(384, 512);
            bodyRectMask.anchoredPosition = new Vector2(bodyRectMask.anchoredPosition.x, 20);


            RectTransform childImg = introBody[0].transform.parent.GetComponent<RectTransform>();
            childImg.anchoredPosition = new Vector2(childImg.anchoredPosition.x, -19);
            
            RectTransform childImg1 = introBody[1].transform.parent.GetComponent<RectTransform>();
            childImg1.anchoredPosition = new Vector2(childImg1.anchoredPosition.x, -103);
            
            RectTransform childImg2 = introBody[2].transform.parent.GetComponent<RectTransform>();
            childImg2.anchoredPosition = new Vector2(childImg2.anchoredPosition.x, 54);

            outlineImages.anchoredPosition = new Vector2(outlineImages.anchoredPosition.x, 112);
        }
    }

    public void ClearMesh()
    {
        Dialogue.Get().SetDialogueBox(mesh);
        Dialogue.Get().ClearCurrentMesh();
    }

    private void TutorialStart()
    {
        tutorialActive = true;
    }

    private bool tutorialActive = false;

    public List<BodyPart> introBody;

    private void Update()
    {
        if (!tutorialActive) { return; }
        float total = 0;
        foreach (BodyPart part in introBody)
        {
            total += part.currentHealth;
        }
        if (total >= 290)
        {
            tutorialActive = false;
            NextLine();
        }
    }
}
