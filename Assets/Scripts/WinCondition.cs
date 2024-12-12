using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class WinCondition : MonoBehaviour
{
    public int nextScene;

    public EnemyAI[] enemies;
    public int enemiesKilled = 0;

    // Start is called before the first frame update
    void Start()
    {
        enemies = FindObjectsByType<EnemyAI>(FindObjectsSortMode.None);
    }

    // Update is called once per frame
    void Update()
    {
        if(enemies.Length > 0)
        {
            enemiesKilled = 0;

            foreach(EnemyAI enemy in enemies)
            {
                if (enemy.dead)
                {
                    enemiesKilled++;
                }
            }

            if(enemiesKilled == enemies.Length)
            {
                SceneManager.LoadScene(nextScene, LoadSceneMode.Single);
            }

        }

        if (Input.GetButtonDown("Cancel"))
        {
            SceneManager.LoadScene(0, LoadSceneMode.Single);
        }

    }
}
