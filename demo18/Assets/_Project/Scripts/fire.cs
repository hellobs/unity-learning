using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class fire : MonoBehaviour {

	public GameObject bomer;
	public GameObject ExplosionPrefab;
	public GameObject WildFirePrefab;
	public Text txtScore;
	// Use this for initialization
	void Start () {
		txtScore = GameObject.Find("ScorePanel").GetComponent<Text>();
	}
	
	// Update is called once per frame
	void Update () {
		if (Input.GetMouseButtonUp(0) == true)
		{
			Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
			RaycastHit hit;
			Vector3 targetPoint;
			if (Physics.Raycast(ray,out hit) == true)
			{
				targetPoint = hit.point;
			}
			else
			{
				targetPoint = new Vector3(0, 0, 0);
			}
			if (WildFirePrefab != null)
			{
                GameObject wild = Instantiate(WildFirePrefab, bomer.transform.position, bomer.transform.rotation);
                wild.transform.parent = bomer.transform;
            }
			Vector3 fireDirec = targetPoint - bomer.transform.position;
			bomer.GetComponent<Rigidbody>().AddForce(fireDirec.normalized*1000f);
		}
	}
	void OnCollisionEnter(Collision collision)
	{
		if (collision.collider.gameObject.name.Contains("Cube")==true)
		{
			if (ExplosionPrefab != null)
			{
                bomer.GetComponent<AudioSource>().Play();
                GameObject exp = Instantiate(ExplosionPrefab, bomer.transform.position, bomer.transform.rotation);
			}
			GlobalData.score++;
			txtScore.text = "得分: " + GlobalData.score.ToString();
			Destroy(bomer, 2f);
		}
	}
}
