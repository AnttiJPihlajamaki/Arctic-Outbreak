using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class NextButton7 : MonoBehaviour
{
    public GameObject next7;
    public TextMeshProUGUI storyText;
    public Button thisButton;
    // Start is called before the first frame update
    void Start()
    {
    }

    public void Next7Button()
    {
        thisButton.interactable = false;
        thisButton.gameObject.GetComponent<Image>().enabled = false;
        AudioManager.instance.PlaySound("Captain4");
        storyText.text = "Captain: That’s new. They’ve never been this organized before. What about the survivors?";
        StartCoroutine(WaitAndAppear(5.7f));
    }
    IEnumerator WaitAndAppear(float waitTime)
    {
        yield return new WaitForSeconds(waitTime);
        next7.SetActive(true);
        thisButton.gameObject.SetActive(false);
    }
}
