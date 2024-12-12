using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ContinueMusic : MonoBehaviour
{
    // Start is called before the first frame update
    public void Resume()
    {
        AudioManager.instance.ResumeMusic();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
