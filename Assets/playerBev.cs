using UnityEngine;
using System.Collections;

public class playerBev : MonoBehaviour {

	// Use this for initialization
	void Start () {
	
	}
	
	// Update is called once per frame
	void Update () {
	
	}

    public void OnCollisionEnter(Collision col)
    {
        //WHEN TOUCHING GROUND
        if (col.gameObject.tag == "GRND")
        {
            //SETS COUNTER
            //SETS PLAYER GLOWING TO INDICATE ATTENTION
            //AFTER COUNTER FINISHED GAME OVER
        }
    }

    public void jump()
    {
        Debug.Log("jumped");
        this.GetComponent<Rigidbody>().AddForce(Vector3.up);
    }
}
