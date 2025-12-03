using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class ManageAudio : MonoBehaviour
{
	private AudioSource _audio;
	private float AudioRefVolume = 0;
	public List<AudioClip> list_Sounds = new List<AudioClip>();
	public List<AudioSource> list_AudioSource = new List<AudioSource>();

	void Start()
	{
		_audio = GetComponent<AudioSource>();
		if (_audio) AudioRefVolume = _audio.volume;
	}

	public void audioFadeIn()
	{
		StopAllCoroutines();
		StartCoroutine(I_audioFadeIn());
	}

	IEnumerator I_audioFadeOut()
	{
		float t = 0;
		while (_audio.volume > .05F)
		{
			t += Time.deltaTime * .01F;
			float tmpVolume = Mathf.LerpUnclamped(_audio.volume, 0, t);
			_audio.volume = tmpVolume;
			yield return null;
		}
		_audio.volume = 0;
		_audio.Stop();
	}

	public void audioFadeOut()
	{
		StopAllCoroutines();
		StartCoroutine(I_audioFadeOut());
	}

	IEnumerator I_audioFadeIn()
	{
		if (!_audio.isPlaying) _audio.Play();
		float t = 0;
		while (_audio.volume < AudioRefVolume - .05F)
		{
			t += Time.deltaTime * .1F;
			float tmpVolume = Mathf.LerpUnclamped(_audio.volume, 1, t);
			_audio.volume = tmpVolume;
			yield return null;
		}
		_audio.volume = AudioRefVolume;
	}

	public void PlayASound(int value)
	{
		if (list_Sounds[value])
		{
			_audio.PlayOneShot(list_Sounds[value]);
		}
	}

	public void PlayASoundFromAudioSource(int value)
	{
		if (list_AudioSource[value])
		{
			list_AudioSource[value].Play();
		}
	}

}
