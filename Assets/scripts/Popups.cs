using NUnit.Framework;
using System.Collections;
using UnityEngine;
using System.Collections.Generic;
using TMPro;

public class Popups : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    //the rate of this popup thing should be effected by the state of the bodyparts too
    public GameObject popup;
    public Transform popupScene;
    public GameObject disposableChild;
    private Transform childThing;

    public CutSceneDialogue textPool;

    public void StartSpawn()
    {
        StartCoroutine("SpawnPopup");
        childThing = Instantiate(disposableChild, popupScene, false).transform;
    }

    private IEnumerator SpawnPopup()
    {
        yield return new WaitForSeconds(3.0f);
        GameObject pop = Instantiate(popup, childThing, false);
        Camera main = Camera.main;
        Vector3 spawnPos = new Vector3(
            Random.Range(-350, 350),
            Random.Range(-250, 250),
            0);
        pop.GetComponent<RectTransform>().anchoredPosition = spawnPos;
        pop.transform.rotation = Quaternion.Euler(0, 0, Random.Range(0, 360));
        pop.transform.GetChild(1).GetComponent<TextMeshProUGUI>().text = textPool.textList[Random.Range(0, textPool.textList.Count)];
        StartCoroutine("SpawnPopup");
    }

    public void StopSpawn()
    {
        StopCoroutine("SpawnPopup");
        if (childThing != null)
        {
            Destroy(childThing.gameObject);
        }
    }
}
