using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PlayerController : MonoBehaviour {


	public float MoveSpeed = 6f; // this is the movespeed
	public float TurnSpeed;

	void Start()
	{
	}
    // this function updates code per frame so we will write the balls movement code in it so that the baall can move freely
    void Update () {
        
		if (Input.GetKey (KeyCode.W)) {
            // this is to make the ball move forward as player presses W
			transform.Translate (Vector3.forward * MoveSpeed * Time.deltaTime);
		}

		if (Input.GetKey (KeyCode.S)) {
            // this is to make the ball move backward as player presses S
			transform.Translate (-Vector3.forward * MoveSpeed * Time.deltaTime);
           
		}
		if (Input.GetKey (KeyCode.A)) {
            // this is to make the ball move left as player presses A
			transform.Translate (Vector3.left * TurnSpeed * Time.deltaTime);
           
        }
		if (Input.GetKey (KeyCode.D)) {
            // this is to make the ball move right as player presses D
            transform.Translate (Vector3.right * TurnSpeed * Time.deltaTime);
		
        }

	}
}
