using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class NextButton8 : MonoBehaviour
{
    public GameObject next8;
    public TextMeshProUGUI storyText;
    public Button thisButton;
    // Start is called before the first frame update
    void Start()
    {
    }

    public void Next8Button()
    {
        thisButton.interactable = false;
        thisButton.gameObject.GetComponent<Image>().enabled = false;
        AudioManager.instance.PlaySound("Staff4");
        storyText.text = "Staff: We managed to evacuate some, but there are still people trapped in the settlement. They’re running out of time. Please, Captain, we need your help.";
        StartCoroutine(WaitAndAppear(8.4f));
    }
    IEnumerator WaitAndAppear(float waitTime)
    {
        yield return new WaitForSeconds(waitTime);
        next8.SetActive(true);
        thisButton.gameObject.SetActive(false);
    }
}
