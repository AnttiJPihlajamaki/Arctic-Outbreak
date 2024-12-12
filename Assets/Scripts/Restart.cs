using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Restart : MonoBehaviour
{
    public int sceneIndex = 1;
    // Start is called before the first frame update
    void Start()
    {
        SceneManager.LoadScene(sceneIndex, LoadSceneMode.Single);
    }

    // Update is called once per frame
    void Update()
    {
    }
}
