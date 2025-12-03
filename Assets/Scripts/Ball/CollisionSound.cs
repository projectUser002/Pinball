using UnityEngine;

public class CollisionSound : MonoBehaviour
{
	public AudioClip a_hit;
	private AudioSource Hit_audio;
	public float volumMax = .1f;
	public bool b_Flipper = false;
	public GameObject Flipper;

	void Start()
	{
		if (!b_Flipper)
			Hit_audio = GetComponent<AudioSource>();
		else
			Hit_audio = Flipper.GetComponent<AudioSource>();
	}


	void OnCollisionEnter(Collision collision)
	{
		if (collision.relativeVelocity.magnitude > 1)
		{
			Hit_audio.volume = collision.relativeVelocity.magnitude * .25f;
			if (Hit_audio.volume > volumMax)
				Hit_audio.volume = volumMax;
			if (a_hit) Hit_audio.clip = a_hit;
			Hit_audio.Play();
		}
	}
}
