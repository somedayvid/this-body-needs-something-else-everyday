using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class Body : MonoBehaviour
{
    public class BodyPart
    {
        float maxHealth;
        float currentHealth;
        float deteriorationRate;

        public BodyPart()
        {

        }

        public void IncreaseHealth()
        {
            print("head health increased");
        }
    }

    public Dictionary<string, BodyPart> bodyParts;

    private float yStart;

    BodyPart currentlyDragging;

    private void Start()
    {
        bodyParts = new Dictionary<string, BodyPart>();
        bodyParts.Add("head", new BodyPart());
        bodyParts.Add("stomach", new BodyPart());
        bodyParts.Add("leg", new BodyPart());
    }

    public void ButtonDown(string bodypart)
    {

        print("Pressed!");
    }

    private void Update()
    {
        Vector2 mousePos = Camera.main.ScreenToWorldPoint(Mouse.current.position.ReadValue());
        Collider2D hit = Physics2D.OverlapPoint(mousePos);

        if(hit != null)
        {
            if (Mouse.current.leftButton.wasPressedThisFrame)
            {
                if (hit.tag == "Part")
                {
                    currentlyDragging = bodyParts[hit.gameObject.name];
                    yStart = Mouse.current.position.ReadValue().y;
                }
            }
        }

        if (yStart < int.MaxValue && Mouse.current.leftButton.wasReleasedThisFrame && currentlyDragging != null)
        {
            if(Mouse.current.position.ReadValue().y > yStart)
            {
                currentlyDragging.IncreaseHealth();
            }

            currentlyDragging = null;
            yStart = int.MaxValue;
        }
    }
}
