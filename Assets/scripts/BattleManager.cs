using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class BattleManager : MonoBehaviour
{
    private Enemy currentEnemy;
    private int questionsToAsk;
    private float currentPatience = 0;
    private float patienceDeteriorationRate;
    private int questionIndex;

    public EnemyList el;

    public float default_chanceToEncounter = 0.10f;
    public float chanceToEncounter;

    public GameObject patienceBar;

    public RectTransform patienceBarRect;

    public TextMeshProUGUI combatDialogueBox;
    private float baseWidth;

    private float maxPatienceStartModifier;
    private void Start()
    {        
        baseWidth = patienceBarRect.sizeDelta.x;
    }

    public void StartLevel()
    {
        Dialogue.Get().SetDialogueBox(combatDialogueBox);
        Dialogue.Get().ToggleDialogue(true);
        NewEnemy(el.list[Random.Range(0, el.list.Count)]);
    }

    public void NewEnemy(Enemy e)
    {
        currentEnemy = e;
        questionsToAsk = Random.Range(1, DayCounter.Get().day + 1);
        questionsToAsk = Mathf.Clamp(questionsToAsk, 1, 5);

        Dialogue.Get().ToggleDialogue(true);

        currentPatience = currentEnemy.maxPatience;
        patienceDeteriorationRate = currentEnemy.losePatienceRate;

        AskAQuestion();
    }

    public void AskAQuestion()
    {
        questionIndex = (int)Random.Range(0, currentEnemy.questionPool.Count - 1.0f);

        Dialogue.Get().SetText(currentEnemy.questionPool[questionIndex]);
    }

    public void Response(int choice)
    {
        if(choice == currentEnemy.correctAnswerPool[questionIndex] || currentEnemy.correctAnswerPool[questionIndex] == 3) 
        {
            //anyways this increases the patience a bit
            //idk hwo much it should increase by
            currentPatience += 100;
            currentPatience = Mathf.Clamp(currentPatience, 0, currentEnemy.maxPatience);
        }
        else
        {
            EnemyAttack();
        }

        if (--questionsToAsk == 0)
        {
            EnemyLeaveDialogue();
        }
        else { AskAQuestion(); }
    }

    public void EnemyAttack()
    {
        Dialogue.Get().SetText(currentEnemy.attackInsultPool[(int)Random.Range(0, currentEnemy.attackInsultPool.Count - 1.0f)]);
        currentPatience *= 0.75f;
    }

    public void EnemyLeaveDialogue()
    {
        Dialogue.Get().SetText(currentEnemy.enemyLeavePool[(int)Random.Range(0, currentEnemy.enemyLeavePool.Count - 1.0f)], 0.15f, EnemyLeaves, 2.0f);
        patienceBar.SetActive(false);
        //i might want to grey out the dialogue options here too so the player doesnt try to click on them while we're leaving
    }

    private void EnemyLeaves()
    {
        currentEnemy = null;
        questionsToAsk = 0;
        currentPatience = 0;
        questionIndex = 0;
        chanceToEncounter = default_chanceToEncounter;

        patienceBar.SetActive(true);

        //give th eplayer the ability to move back
        Dialogue.Get().ToggleDialogue(false);
    }

    public void CheckMovement(int direction)
    {
        if (MapManager.Get().CheckMove(direction))
        {
            if (MapManager.Get().AreWeThere())
            {
                ScenesManager.Get().DayFinished();
            }
            else
            {
                if (Random.Range(0.0f, 100.0f) < chanceToEncounter)
                {
                    chanceToEncounter = default_chanceToEncounter;
                    NewEnemy(el.GetRandomEnemy());
                    print("soemhow tell the player that even if you do everything right, you may fail");
                }
                else
                {
                    chanceToEncounter *= 1.15f;
                }
            }
        }
        else
        {
            print("tell the player taht they went the wrong way");
            NewEnemy(el.GetRandomEnemy());
        }
    }

    private void Update()
    {
        if(currentEnemy == null) { return; }

        currentPatience -= Time.deltaTime * patienceDeteriorationRate;
        
        if (currentPatience <= 0)
        {
            //something bad happens
        }

        patienceBarRect.sizeDelta = new Vector2(baseWidth * (currentPatience/currentEnemy.maxPatience) ,patienceBarRect.sizeDelta.y);
    }
}
