using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;

public class ScenesManager : MonoBehaviour
{
    public GameObject winScene;
    public TextMeshProUGUI winMesh;

    public Intro intro;
    public MapManager mm;
    public BattleManager bm;
    public GameObject introScene;
    public GameObject battleCanvas;
    public Body body;
    public Popups pu;

    public CutSceneDialogue itemList;

    public TextMeshProUGUI directionsMesh;

    public static ScenesManager instance;

    public GameObject gameOverScreen;
    public TextMeshProUGUI gameOverMesh;
    public static ScenesManager Get()
    {
        return instance;
    }
    private void Awake()
    {
        instance = this;
    }

    public void ShowWinDay()
    {
        winScene.SetActive(true);
        //StartCoroutine
    }

    private void Start()
    {
        intro.PlayIntro(IntroEnded);
    }

    //BRO WHOTF CODED TS :SOB:
    private void IntroEnded()
    {
        Dialogue.Get().SetText("Today it's " + itemList.textList[Random.Range(0, itemList.textList.Count)], 0.08f, ShowDirections);
    }

    private void ShowDirections()
    {
        Dialogue.Get().SetText("To get to the store I have to go... \n", 0.12f, PrintPath);
    }

    private void PrintPath()
    {
        mm.GenerateNewPath();
        string directions = string.Empty;
        string[] intToDir = new string[3] { "Left", "Forward", "Right" };
        for (int i = 0; i < mm.directionsPath.Count; i++)
        {
            directions += intToDir[mm.directionsPath[i]];
            if (i != mm.directionsPath.Count - 1)
            {
                directions += ", ";
            }
        }
        Dialogue.Get().SetDialogueBox(directionsMesh);
        Dialogue.Get().SetText(directions, 0.07f, GameplayStart, 4.0f);
    }

    private void GameplayStart()
    {
        Dialogue.Get().ClearCurrentMesh();
        intro.ClearMesh();
        introScene.SetActive(false);
        battleCanvas.SetActive(true);
        DayCounter.Get().IterateDay();
        pu.StartSpawn();
        bm.StartLevel();
    }

    public void DayFinished()
    {
        body.Reset();
        mm.IncreasePathLength(2);
        pu.StopSpawn();
        battleCanvas.SetActive(false);
        winScene.SetActive(true);
        Dialogue.Get().SetDialogueBox(winMesh);
        Dialogue.Get().SetText("You did it, but there is still tomorrow and unfortunately..", 0.12f, BackToIntro);
    }

    private void BackToIntro()
    {
        winScene.SetActive(false);
        intro.ToggleMesh(true);
        intro.skipIntro = true;
        intro.NextLine();
    }

    public bool gameover = false;

    public void GameOver()
    {
        pu.StopSpawn();
        Dialogue.Get().ToggleDialogue(false);
        Dialogue.Get().ToggleJustDirections(false);
        battleCanvas.SetActive(false);
        gameover = true;
        gameOverScreen.SetActive(true);
        Dialogue.Get().SetDialogueBox(gameOverMesh);
        Dialogue.Get().SetText("You did not make it to the store. I think it was day " + DayCounter.Get().day.ToString(), 0.09f, ReloadGame);
    }

    private void ReloadGame()
    {
        SceneManager.LoadScene(0);
    }
}
