using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
public class GameOver : MonoBehaviour {

    public Canvas gameOverPanel;
    public int levelToLoad;

	void Start()
	{
        // this is to run the game first
		Time.timeScale = 1;
	}

    // this function is called when the ball collides with the wall
    void OnTriggerEnter(Collider other)
    {
        if(other.tag == "wall")
        {
            // this will make the gameover panel condition true and gameover panel will appear
            gameOverPanel.gameObject.SetActive(true);
			Time.timeScale = 0;
        }
    }
	
    // this is a restart button which when clicked will load the same level
    public void Restart()
    {
        Application.LoadLevel(levelToLoad);
    }
}
