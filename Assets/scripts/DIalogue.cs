using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;
using UnityEngine.UI;

//should really be caleld ui thingy wtv
public class Dialogue : MonoBehaviour
{
    private TextMeshProUGUI text;

    public GameObject dialogueBubble;
    public GameObject directionalOptions;
    public int charIndex = 0;

    private UnityAction action;
    private float textSpeed;

    public bool moving = false;

    public static Dialogue instance;

    public bool waitForPlayerInput;

    public static Dialogue Get()
    {
        return instance;
    }

    private void Awake()
    {
        instance = this;
    }

    public void SetDialogueBox(TextMeshProUGUI mesh)
    {
        text = mesh;
    }

    public void ToggleDialogue(bool ol)
    {
        dialogueBubble.SetActive(ol);
        directionalOptions.SetActive(!ol);
    }

    public void SetText(string line, float textSpeed = 0.15f, UnityAction onComplete = null)
    {
        text.text = line;
        action = onComplete;
        charIndex = 0;
        this.textSpeed = textSpeed;
        text.maxVisibleCharacters = 0;
        StartCoroutine("WriteChar");
    }

    private IEnumerator WriteChar()
    {
        yield return new WaitForSeconds(textSpeed);
        charIndex++;
        text.maxVisibleCharacters = charIndex;
        if (charIndex >= text.text.Length)
        {
            waitForPlayerInput = true;
        }
        else
        {
            StartCoroutine("WriteChar");
        }
    }

    private void Update()
    {
        if (waitForPlayerInput)
        {
            if (Mouse.current.leftButton.wasPressedThisFrame)
            {
                action?.Invoke();
                waitForPlayerInput = false;
            }
        }
    }
}
