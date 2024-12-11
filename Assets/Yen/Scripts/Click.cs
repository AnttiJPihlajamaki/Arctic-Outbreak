using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Click : MonoBehaviour
{
    public void ClickButton()
    {
        // Play sound
        AudioManager.instance.PlaySound("Click");
    }
}
