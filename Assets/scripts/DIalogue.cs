using TMPro;
using UnityEngine;
using UnityEngine.UI;

//should really be caleld ui thingy wtv
public class Dialogue : MonoBehaviour
{
    public TextMeshProUGUI text;

    public GameObject dialogueCanvas;

    public TextMeshProUGUI btn1;
    public TextMeshProUGUI btn2;
    public TextMeshProUGUI btn3;

    public Image btn1Image;
    public Image btn2Image;
    public Image btn3Image;

    public Sprite image1;
    public Sprite image2;
    public Sprite image3;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void ToggleDialogue(bool ol)
    {
        dialogueCanvas.SetActive(ol);
    }

    public void SetText(string line)
    {
        text.text = line;
    }

    public void SetToMovement()
    {
        btn1Image.sprite = image1;
        btn2Image.sprite = image2;
        btn3Image.sprite = image3;

        btn1.text = string.Empty;
        btn2.text = string.Empty;
        btn3.text = string.Empty;
    }   
        
    public void SetToAnswers()
    {
        btn1.text = "Yes";
        btn2.text = "Maybe";
        btn3.text = "No";

        btn1Image.sprite = null;
        btn2Image.sprite = null;
        btn3Image.sprite = null;
    }
}
