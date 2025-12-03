using UnityEngine;

public class Bumper_js : MonoBehaviour
{

	[Header("Infos to missions")]
	public int index;
	public GameObject[] Parent_Manager;
	public string functionToCall = "Counter";
	[Header("Force applied to the ball")]
	public float bumperForce = .6f;
	[Header("Bumper sound")]
	public AudioClip Sfx_Hit;
	private AudioSource sound_;





	void Start()
	{
		sound_ = GetComponent<AudioSource>();   
	}

	void OnCollisionEnter(Collision collision)
	{
		ContactPoint[] tmpContact = collision.contacts;
		foreach (ContactPoint contact in tmpContact)
		{
			Rigidbody rb = contact.otherCollider.GetComponent<Rigidbody>();
			float t = collision.relativeVelocity.magnitude;
			rb.velocity = new Vector3(rb.velocity.x * .25f, rb.velocity.y * .25f, rb.velocity.z * .25f);
			rb.AddForce(-1 * contact.normal * bumperForce, ForceMode.VelocityChange);
		}

		if (Sfx_Hit) sound_.PlayOneShot(Sfx_Hit);

		for (var j = 0; j < Parent_Manager.Length; j++)
		{
			Parent_Manager[j].SendMessage(functionToCall, index);
		}
	}
}
