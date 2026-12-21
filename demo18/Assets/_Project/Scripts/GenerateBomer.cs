using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GenerateBomer : MonoBehaviour {
	public GameObject bomberPrefab;
	public Transform player;
	// Use this for initialization
	void Start () {
		
	}
	
	// Update is called once per frame
	void Update () {
		if (Input.GetKeyUp(KeyCode.R) == true)
		{
			if (GameObject.Find("Bullet")==null)
			{
				GameObject bomer_new = Instantiate(bomberPrefab, player.transform.position + player.transform.forward * 2, player.transform.rotation);
				bomer_new.name = "Bullet";
			}
		}
	}
}
