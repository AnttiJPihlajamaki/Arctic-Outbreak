using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class NextButton3 : MonoBehaviour
{
    public GameObject next3;
    public TextMeshProUGUI storyText;
    public Button thisButton;
    // Start is called before the first frame update
    void Start()
    {
    }

    public void Next3Button()
    {
        thisButton.interactable = false;
        thisButton.gameObject.GetComponent<Image>().enabled = false;
        AudioManager.instance.PlaySound("Captain2");
        storyText.text = "Captain: The Cryptids? Are you sure? We haven't had sightings in months.";
        StartCoroutine(WaitAndAppear(6.0f));
    }
    IEnumerator WaitAndAppear(float waitTime)
    {
        yield return new WaitForSeconds(waitTime);
        next3.SetActive(true);
        thisButton.gameObject.SetActive(false);
    }
}
