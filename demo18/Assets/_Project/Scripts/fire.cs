using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class fire : MonoBehaviour {

	public GameObject bomer;
	// Use this for initialization
	void Start () {
		
	}
	
	// Update is called once per frame
	void Update () {
		if (Input.GetMouseButtonUp(0) == true)
		{
			bomer.GetComponent<Rigidbody>().AddForce(0,0,1000f);
		}
		
	}
}
