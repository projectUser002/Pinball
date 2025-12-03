using UnityEngine;

public class Ball : MonoBehaviour
{
	private Rigidbody rb;
	private TrailRenderer trail;
	public float maxSpeed = 25;
	public float Speed_To_Activate_Trail = .5f;
	private bool b_trail = true;
	private Vector3 tmp_vel;
	private AudioSource roll_audio;
	private bool once = false;
	public float min_Mag_roll_audio = 1; 
	private float tmp_Save_Min_Mag = 0;

	void Start()
	{		
		rb = GetComponent<Rigidbody>();
		trail = GetComponent<TrailRenderer>();
		roll_audio = GetComponent<AudioSource>();

	}

	void FixedUpdate()
	{
		if (rb.velocity.magnitude > maxSpeed)
		{
			rb.velocity
			= rb.velocity.normalized * maxSpeed;
		}

		if (b_trail && rb.velocity.magnitude > Speed_To_Activate_Trail)
		{
			trail.enabled = true;
			b_trail = false;
		}
		if (!b_trail && rb.velocity.magnitude < Speed_To_Activate_Trail)
		{
			trail.enabled = false;
			b_trail = true;
		}

		if (rb.velocity.magnitude > min_Mag_roll_audio && once)
		{
			roll_audio.Play();
			once = false;
		}
		else if (rb.velocity.magnitude <= min_Mag_roll_audio && !once)
		{
			roll_audio.Stop();
			roll_audio.pitch = 1;
			once = true;
		}

		if (!once && tmp_Save_Min_Mag == 0)
		{
			roll_audio.pitch = rb.velocity.magnitude / 2.5f;
		}

	}


	public void Ball_Pause()
	{
		if (!rb.isKinematic)
		{
			tmp_vel = rb.velocity;
			rb.isKinematic = true;
		}
		else
		{
			rb.isKinematic = false;
			rb.velocity = tmp_vel;
		}

	}



	public void OnTriggerEnter(Collider other)
	{
		if (other.transform.tag == "Ramp_Sound" && tmp_Save_Min_Mag == 0)
		{
			Debug.Log("Ramp SOund Start");
			tmp_Save_Min_Mag = min_Mag_roll_audio;
			min_Mag_roll_audio = 0;
		}
		else if (other.transform.tag == "Ramp_Sound")
		{
			Debug.Log("Ramp SOund Stop ");
			min_Mag_roll_audio = tmp_Save_Min_Mag;
			tmp_Save_Min_Mag = 0;
		}
		if (other.transform.tag == "DeathZone")
		{
			Debug.Log("Ball in death zone");
			GameInfoManager.Instance.BallLost();
		}
	}
}
