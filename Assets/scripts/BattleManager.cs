using System.Collections;
using UnityEngine;

public class BattleManager : MonoBehaviour
{
    public Enemy currentEnemy;
    private int questionsToAsk;
    private float currentPatience = 0;
    private int questionIndex;

    public Dialogue d;
    public MapManager mm;
    public EnemyList el; 

    public float default_chanceToEncounter = 0.10f;
    public float chanceToEncounter;

    private void Start()
    {
        StartLevel();
        d.ToggleDialogue(false);
    }

    private void StartLevel()
    {
        mm.GenerateNewPath();
    }

    public void NewEnemy(Enemy e)
    {
        currentEnemy = e;
        questionsToAsk = currentEnemy.questionsAsked;

        d.ToggleDialogue(true);

        currentPatience = currentEnemy.maxPatience;

        AskAQuestion();
    }

    public void AskAQuestion()
    {
        questionIndex = (int)Random.Range(0, currentEnemy.questionPool.Count - 1.0f);

        d.SetText(currentEnemy.questionPool[questionIndex]);
    }

    public void Response(int choice)
    {
        if(choice == currentEnemy.correctAnswerPool[questionIndex]) 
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
            StartCoroutine("EnemyLeaves");
        }
        else { AskAQuestion(); }
    }

    public void EnemyAttack()
    {
        d.SetText(currentEnemy.attackInsultPool[(int)Random.Range(0, currentEnemy.attackInsultPool.Count - 1.0f)]);
        print("the player should have taken dmg here");
    }

    public IEnumerator EnemyLeaves()
    {
        d.SetText(currentEnemy.enemyLeavePool[(int)Random.Range(0, currentEnemy.enemyLeavePool.Count - 1.0f)]);

        yield return new WaitForSeconds(2.5f);
        
        currentEnemy = null;
        questionsToAsk = 0;
        currentPatience = 0;
        questionIndex = 0;
        chanceToEncounter = default_chanceToEncounter;

        //give th eplayer the ability to move back
        d.ToggleDialogue(false);
    }

    public void CheckMovement(int direction)
    {
        if (mm.CheckMove(direction))
        {
            if (mm.AreWeThere())
            {
                print("we mad eit");
            }
            else
            {
                if (Random.Range(0.0f, 100.0f) < chanceToEncounter)
                {
                    chanceToEncounter = default_chanceToEncounter;
                    NewEnemy(el.GetRandomEnemy());
                }
                else
                {
                    chanceToEncounter *= 1.15f;
                }
            }
        }
        else
        {
            NewEnemy(el.GetRandomEnemy());
        }
    }

    private void Update()
    {
        currentPatience -= Time.deltaTime;
        if (currentPatience <= 0)
        {
            //something bad happens
        }
    }
}
