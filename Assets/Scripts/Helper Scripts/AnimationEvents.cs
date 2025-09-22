using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AnimationEvents : MonoBehaviour {

	public GameObject player, playButton;

	void DeactivateGameObjects() {
		player.SetActive (false);
		playButton.SetActive (false);
	}

	void ActivateGameObjects() {
		player.SetActive (true);
		playButton.SetActive (true);
	}

	void OnTriggerEnter(Collider target) {
		if (target.tag == MyTags.PLAYER_TAG) {
			
		}
	}

	void OnTriggerExit(Collider target) {
		if (target.tag == MyTags.PLAYER_TAG) {
			
		}
	}

}


































