using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class Story : MonoBehaviour
{
    public TextMeshProUGUI storyText;
    // Start is called before the first frame update
    void Start()
    {
        AudioManager.instance.PlaySound("Phone");
        StartCoroutine(WaitAndPrint(10.0f));
    }

    IEnumerator WaitAndPrint(float waitTime)
    {
        yield return new WaitForSeconds(waitTime);
        storyText.text = "Captain: Hello?";
    }
}
