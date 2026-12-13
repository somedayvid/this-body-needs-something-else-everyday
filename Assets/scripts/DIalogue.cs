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
    private int charIndex = 0;

    private UnityAction action;
    private float textSpeed;

    private bool waitForPlayerInput;
    private float autoAdvanceTime;
    public GameObject continueIcon;

    public static Dialogue instance;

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

    public void ToggleJustDirections(bool ol)
    {
        directionalOptions.SetActive(ol);
    }

    public void SetText(string line, float textSpeed = 0.15f, UnityAction onComplete = null, float autoAdvanceTime = 0.0f)
    {
        text.text = line;
        action = onComplete;
        this.autoAdvanceTime = autoAdvanceTime;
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
            if (autoAdvanceTime > 0)
            {
                yield return new WaitForSeconds(autoAdvanceTime);
                action?.Invoke();
            }
            else
            {
                waitForPlayerInput = true;
            }
        }
        else
        {
            StartCoroutine("WriteChar");
        }
    }

    public void ClearCurrentMesh()
    {
        text.text = "";
    }

    private void Update()
    {
        if (waitForPlayerInput)
        {
            if (!continueIcon.activeInHierarchy)
            {
                continueIcon.SetActive(true);
            }
            if (Mouse.current.leftButton.wasPressedThisFrame)
            {
                action?.Invoke();
                AudioManager.Get().PlaySound("click");
                waitForPlayerInput = false;
                continueIcon.SetActive(false);
            }
        }
    }
}
