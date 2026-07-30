using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class BackToMenu : MonoBehaviour {

    // this function will call the home screen
    public void back()
    {
        Application.LoadLevel(0);
    }
}
