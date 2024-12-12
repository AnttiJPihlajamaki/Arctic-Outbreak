using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class NextButton9 : MonoBehaviour
{
    public GameObject next9;
    public TextMeshProUGUI storyText;
    public Button thisButton;
    // Start is called before the first frame update
    void Start()
    {
    }

    public void Next9Button()
    {
        thisButton.interactable = false;
        thisButton.gameObject.GetComponent<Image>().enabled = false;
        AudioManager.instance.PlaySound("Captain5");
        storyText.text = "Captain: I will come now. Take care of the survivors.";
        StartCoroutine(WaitAndAppear(3.7f));
    }
    IEnumerator WaitAndAppear(float waitTime)
    {
        yield return new WaitForSeconds(waitTime);
        next9.SetActive(true);
        thisButton.gameObject.SetActive(false);
    }
}
