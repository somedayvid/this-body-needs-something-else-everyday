using System.Collections;
using UnityEngine;

public class PopupObject : MonoBehaviour
{
    private RectTransform rt;
    private void Start()
    {
        rt = GetComponent<RectTransform>();
        StartCoroutine("IncreaseScale");
    }

    private IEnumerator IncreaseScale()
    {
        yield return new WaitForSeconds(10.0f);
        rt.localScale = rt.localScale * (Time.deltaTime * 1.1f);
    }
}
