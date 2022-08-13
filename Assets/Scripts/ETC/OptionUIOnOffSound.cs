using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class OptionUIOnOffSound : MonoBehaviour
{
    [SerializeField] private SoundManager.SoundData UI_Open;
    [SerializeField] private SoundManager.SoundData UI_Close;

	private void OnEnable()
	{
		SoundManager.Instance.Play(UI_Open);
	}

	private void OnDisable()
	{
		SoundManager.Instance.Play(UI_Close);
	}
}
