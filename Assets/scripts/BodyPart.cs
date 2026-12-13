using NUnit.Framework;
using UnityEngine;
using UnityEngine.Events;
using System.Collections.Generic;
using UnityEngine.UI;

public class BodyPart : MonoBehaviour
{
    public List<Sprite> deteriorationImageList;

    public float maxHealth = 100.0f;
    public float currentHealth;
    public float healthOverride;
    public bool introThing = false;

    public float deteriorationRate;

    public UnityEvent<BodyPartState> stateChanged;

    public BodyPartState currentState;
    private BodyPartState previousState;

    private Image img;

    private void Start()
    {
        currentState = BodyPartState.OKAY;
        currentHealth = maxHealth;
        currentHealth = healthOverride;
        img = GetComponent<Image>();
    }

    private void Update()
    {
        if (ScenesManager.Get().gameover) return;
        currentHealth -= deteriorationRate * Time.deltaTime;
        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);
        if (currentHealth >= 85)
        {
            currentState = BodyPartState.OKAY;
            img.sprite = deteriorationImageList[0];
        }
        else if(currentHealth >= 60)
        {
            currentState = BodyPartState.NUMB;
            img.sprite = deteriorationImageList[1];
        }
        else if (currentHealth >= 30)
        {
            currentState = BodyPartState.DROOPING;
            img.sprite = deteriorationImageList[2];

        }
        else if(currentHealth >= 10)
        {
            currentState = BodyPartState.MELTING;
            img.sprite = deteriorationImageList[3];

        }
        else if(currentHealth <= 0)
        {
            currentState = BodyPartState.DISASTER;
            img.sprite = deteriorationImageList[3];

        }
    }
    public void IncreaseHealth(float amt)
    {
        currentHealth += amt;
    }

    public void DecreaseHealth(float amt)
    {
        currentHealth -= amt;
    }

    public void Reset()
    {
        currentHealth = maxHealth;
    }
}
