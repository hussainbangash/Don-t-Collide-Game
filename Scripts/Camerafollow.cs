using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraFollow : MonoBehaviour {

	public Transform target;
	public float smoothing = 5f;

	Vector3 offset ; 


	void Start () {
		offset = transform.position - target.position; 
	}
    // this function will make the camera follow the ball with a little delay
	void FixedUpdate () {
		Vector3 TargetCamPos = target.position + offset;
		transform.position = Vector3.Lerp(transform.position, TargetCamPos, smoothing*Time.deltaTime); 
	}
}
