using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GenerateBomer : MonoBehaviour {
	public GameObject bomberPrefab;
	public Transform player;
	public GameObject camera;
	public GameObject WallPrefab;
    public GameObject PopMenu;
    public bool ispopmenu = false;
	public bool ismiaozhun = true;
	// Use this for initialization
	void Start () {
		GenerateWall();
	}
	public void ReLoad()
	{
		Time.timeScale = 1;
		SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        DynamicGI.UpdateEnvironment();
    }
	public void Quit()
	{
		EditorApplication.Exit(0);
		//Application.Quit();
	}
	void GenerateWall()
	{
		Terrain terrain = Terrain.activeTerrain;
		Vector3 forward = player.transform.forward;
		forward.y = 0;
		forward.Normalize();
		Vector3 left = -player.transform.right;
		left.y = 0;
		left.Normalize();
		for (int i = 0; i < 10; i++)
		{
			int col = i % 5;
			int row = i / 5;
			float lateral = -8f + col * 8f + Random.Range(-1f, 1f);
			float distance = 18f + row * 14f + Random.Range(-1f, 1f);
			Vector3 pos = player.transform.position + left * lateral + forward * distance;
			if (terrain != null)
			{
				pos.y = terrain.SampleHeight(pos) + terrain.transform.position.y;
			}
			float rotY = Random.Range(0, 360f);
			Quaternion rot = Quaternion.Euler(0, rotY, 0);
			GameObject newWall = Instantiate(WallPrefab, pos, rot);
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
		if (Input.GetKeyUp(KeyCode.Escape) == true)
		{
			ispopmenu = !ispopmenu;
			if (ispopmenu == true)
			{
				PopMenu.SetActive(true);
				Time.timeScale = 0;
			}
			else
			{
                PopMenu.SetActive(false);
				Time.timeScale = 1;
            }
		}
	}
}
