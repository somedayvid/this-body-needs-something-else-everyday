using TMPro;
using UnityEngine;
using UnityEngine.UI;

//should really be caleld ui thingy wtv
public class Dialogue : MonoBehaviour
{
    public TextMeshProUGUI text;

    public GameObject dialogueBubble;
    public GameObject directionalOptions;

    public bool moving = false;

    public void ToggleDialogue(bool ol)
    {
        dialogueBubble.SetActive(ol);
        directionalOptions.SetActive(!ol);
    }

    public void SetText(string line)
    {
        text.text = line;
    }
}
