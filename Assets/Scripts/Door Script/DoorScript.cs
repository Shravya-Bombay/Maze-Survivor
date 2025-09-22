using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DoorScript : MonoBehaviour {

	private Animator anim;

	void Start () {
		anim = GetComponent<Animator> ();	
	}

	void OnTriggerEnter(Collider target) {
		if (target.tag == MyTags.PLAYER_TAG) {
			anim.Play ("Open");
		}
	}

	void OnTriggerExit(Collider target) {
		if (target.tag == MyTags.PLAYER_TAG) {
			anim.Play ("Close");
		}
	}

} // class
