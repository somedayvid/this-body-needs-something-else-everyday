using System.Collections;
using UnityEngine;

public class BattleManager : MonoBehaviour
{
    public Enemy currentEnemy;
    private int questionsToAsk;
    private float currentPatience = 0;
    private int questionIndex;

    public Dialogue d;

    private void Start()
    {
        NewEnemy(currentEnemy);
    }

    public void NewEnemy(Enemy e)
    {
        currentEnemy = e;
        questionsToAsk = currentEnemy.questionsAsked;

        d.ToggleDialogue(true);
        d.SetToAnswers();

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

        //give th eplayer the ability to move back
        d.SetToMovement();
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
