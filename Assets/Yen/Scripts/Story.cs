using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class Story : MonoBehaviour
{
    public GameObject next1;
    public GameObject skipButton;
    public TextMeshProUGUI storyText;
    // Start is called before the first frame update
    void Start()
    {
        AudioManager.instance.PauseMusic();
        AudioManager.instance.PlaySound("Phone");
        StartCoroutine(WaitAndPrint(10.0f));
    }

    IEnumerator WaitAndPrint(float waitTime)
    {
        yield return new WaitForSeconds(waitTime);
        storyText.text = "Captain: Hello?";
        AudioManager.instance.PlaySound("Captain1");
        yield return new WaitForSeconds(1.0f);
        next1.SetActive(true);
        skipButton.SetActive(true);
    }
}
