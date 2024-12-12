using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class NextButton5 : MonoBehaviour
{
    public GameObject next5;
    public TextMeshProUGUI storyText;
    public Button thisButton;
    // Start is called before the first frame update
    void Start()
    {
    }

    public void Next5Button()
    {
        thisButton.interactable = false;
        thisButton.gameObject.GetComponent<Image>().enabled = false;
        AudioManager.instance.PlaySound("Captain3");
        storyText.text = "Captain: How many of them? Did you notice any patterns in their attack?";
        StartCoroutine(WaitAndAppear(4.5f));
    }
    IEnumerator WaitAndAppear(float waitTime)
    {
        yield return new WaitForSeconds(waitTime);
        next5.SetActive(true);
        thisButton.gameObject.SetActive(false);
    }
}
