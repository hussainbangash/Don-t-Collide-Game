using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SeasonMgr : MonoBehaviour {

    // this is the play button that willdiect the player to first level
    public void playGame()
    {
        Application.LoadLevel(1);
    }

}
