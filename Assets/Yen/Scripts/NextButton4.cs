using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class NextButton4 : MonoBehaviour
{
    public GameObject next4;
    public TextMeshProUGUI storyText;
    public Button thisButton;
    // Start is called before the first frame update
    void Start()
    {
    }

    public void Next4Button()
    {
        thisButton.interactable = false;
        thisButton.gameObject.GetComponent<Image>().enabled = false;
        AudioManager.instance.PlaySound("Staff2");
        storyText.text = "Staff: I saw them with my own eyes. They're bigger, faster—and angrier. We tried to hold them off, but nothing worked. We’re out of options, Captain.";
        StartCoroutine(WaitAndAppear(10.7f));
    }
    IEnumerator WaitAndAppear(float waitTime)
    {
        yield return new WaitForSeconds(waitTime);
        next4.SetActive(true);
        thisButton.gameObject.SetActive(false);
    }
}
