using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class NextButton6 : MonoBehaviour
{
    public GameObject next6;
    public TextMeshProUGUI storyText;
    public Button thisButton;
    // Start is called before the first frame update
    void Start()
    {
    }

    public void Next6Button()
    {
        thisButton.interactable = false;
        thisButton.gameObject.GetComponent<Image>().enabled = false;
        AudioManager.instance.PlaySound("Staff3");
        storyText.text = "Staff: At least a dozen, maybe more. They came from the frozen ocean, right at dusk. They tore through the barricades like they\n" + "were paper. It’s like they’ve gotten smarter… coordinated.";
        StartCoroutine(WaitAndAppear(13.0f));
    }
    IEnumerator WaitAndAppear(float waitTime)
    {
        yield return new WaitForSeconds(waitTime);
        next6.SetActive(true);
        thisButton.gameObject.SetActive(false);
    }
}
