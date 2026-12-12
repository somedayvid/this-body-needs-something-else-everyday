using UnityEngine;
using UnityEngine.Events;

public class BodyPart : MonoBehaviour
{
    public float maxHealth = 100.0f;
    private float currentHealth;

    public float deteriorationRate;

    public UnityEvent<BodyPartState> stateChanged;

    private BodyPartState currentState;
    private BodyPartState previousState;

    private void Start()
    {
        currentState = BodyPartState.OKAY;
    }

    private void Update()
    {
        currentHealth -= deteriorationRate * Time.deltaTime;
        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);
        if (currentHealth >= 85)
        {
            currentState = BodyPartState.OKAY;
        }
        else if(currentHealth >= 60)
        {
            currentState = BodyPartState.NUMB;
        }
        else if (currentHealth >= 30)
        {
            currentState = BodyPartState.DROOPING;
        }
        else if(currentHealth >= 10)
        {
            currentState = BodyPartState.MELTING;
        }
        else if(currentHealth <= 0)
        {
            currentState = BodyPartState.DISASTER;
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
}
