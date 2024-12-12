using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class NextButton10 : MonoBehaviour
{
    public GameObject next9;
    public TextMeshProUGUI storyText;
    public Button thisButton;
    // Start is called before the first frame update
    void Start()
    {
    }

    public void Next10Button()
    {
        thisButton.interactable = false;
        thisButton.gameObject.GetComponent<Image>().enabled = false;
        AudioManager.instance.PlaySound("Staff5");
        storyText.text = "Staff: Yes, sir. On it.";
        StartCoroutine(WaitAndAppear(2.0f));
    }
    IEnumerator WaitAndAppear(float waitTime)
    {
        yield return new WaitForSeconds(waitTime);
        next9.SetActive(true);
        thisButton.gameObject.SetActive(false);
    }
}
