using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class NextButton2 : MonoBehaviour
{
    public GameObject next2;
    public TextMeshProUGUI storyText;
    public Button thisButton;
    // Start is called before the first frame update
    void Start()
    {
    }

    public void Next2Button()
    {
        thisButton.interactable = false;
        thisButton.gameObject.GetComponent<Image>().enabled = false;
        AudioManager.instance.PlaySound("Staff1");
        storyText.text = "Staff: Captain, I need your help! The Cryptids—they’re back! They've already attacked the settlement, and so many people… they didn’t make it.";
        StartCoroutine(WaitAndAppear(11.0f));
    }
    IEnumerator WaitAndAppear(float waitTime)
    {
        yield return new WaitForSeconds(waitTime);
        next2.SetActive(true);
        thisButton.gameObject.SetActive(false);
    }
}
