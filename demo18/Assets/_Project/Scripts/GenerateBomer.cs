using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GenerateBomer : MonoBehaviour {
	public GameObject bomberPrefab;
	public Transform player;
	public GameObject camera;
	public GameObject WallPrefab;
	public bool ismiaozhun = true;
	// Use this for initialization
	void Start () {
		GenerateWall();
	}
	void GenerateWall()
	{
		for (int i = 0; i < 10; i++)
		{
			float x = Random.Range(-80f, -180f);
			float z = Random.Range(-180f,-270f);
			Vector3 pos = new Vector3(x, 0, z);
			float rotY = Random.Range(0, 360f);
			Quaternion rot = Quaternion.Euler(0, rotY, 0);
			GameObject newWall = Instantiate(WallPrefab, player.transform.position + pos, rot);
		}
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
		if (Input.GetKeyUp(KeyCode.F) == true)
		{
			ismiaozhun = !ismiaozhun;
			if (ismiaozhun == true)
			{
				camera.GetComponent<Camera>().fieldOfView = 15f;
			}
			else
			{
                camera.GetComponent<Camera>().fieldOfView = 60f;
            }
		}
	}
}
