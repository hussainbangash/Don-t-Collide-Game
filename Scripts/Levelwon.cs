using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class LevelWon : MonoBehaviour {

    public Canvas win;
    public int levelToLoad;

	void Start () {
		
	}
	
	// Update is called once per frame
	void Update () {
		
	}

    // this function is called when the ball crosses the finish line
    void OnTriggerEnter(Collider other)
    {
        if (other.tag == "Player")
        {
            // if the ball crosses the finish line then next level is loaded
            Application.LoadLevel(levelToLoad);
        }
    }
}
