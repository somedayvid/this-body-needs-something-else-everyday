using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
public enum BodyPartState
{
    OKAY,
    NUMB,
    DROOPING,
    MELTING,
    DISASTER
}

public class Body : MonoBehaviour
{
    public Dictionary<string, BodyPart> bodyParts;
    public List<BodyPart> bodyPartList;

    private float yStart;

    BodyPart currentlyDragging;

    private void Start()
    {
        bodyParts = new Dictionary<string, BodyPart>();
        bodyParts.Add("head", bodyPartList[0]);
        bodyParts.Add("stomach", bodyPartList[1]);
        bodyParts.Add("leg", bodyPartList[2]);
    }

    public void ButtonDown(string bodypart)
    {
        //print("Pressed!");
    }

    public void Reset()
    {
        foreach(string s in bodyParts.Keys)
        {
            bodyParts[s].Reset();
        }
    }

    private void Update()
    {
        if (ScenesManager.Get().gameover) return;

        if (bodyParts["head"].currentHealth < 1.0f && bodyParts["stomach"].currentHealth < 1.0f && bodyParts["leg"].currentHealth < 1.0f 
            && bodyParts["head"].gameObject.activeInHierarchy)
        {
            ScenesManager.Get().GameOver();
        }

        Vector2 mousePos = Camera.main.ScreenToWorldPoint(Mouse.current.position.ReadValue());
        Collider2D hit = Physics2D.OverlapPoint(mousePos);

        if(hit != null)
        {
            if (Mouse.current.leftButton.wasPressedThisFrame)
            {
                if (hit.tag == "Part")
                {
                    currentlyDragging = hit.GetComponent<BodyPart>();
                    yStart = Mouse.current.position.ReadValue().y;
                    print("UPPIES");
                }
                if(hit.tag == "Popup")
                {
                    AudioManager.Get().PlaySound("click");
                    Destroy(hit.gameObject);
                }
            }
        }

        if (yStart < int.MaxValue && Mouse.current.leftButton.wasReleasedThisFrame && currentlyDragging != null)
        {
            if(Mouse.current.position.ReadValue().y > yStart)
            {
                //TODO test thsi valeu
                if (currentlyDragging.introThing)
                {
                    currentlyDragging.IncreaseHealth(25.0f);
                }
                else currentlyDragging.IncreaseHealth(10.0f);
                AudioManager.Get().PlaySound("stretch");
            }

            currentlyDragging = null;
            yStart = int.MaxValue;
        }
    }
}
