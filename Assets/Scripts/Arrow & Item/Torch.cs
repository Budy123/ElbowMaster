using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Torch : MonoBehaviour
{
    public SoundManager.SoundData torchSound;

    private void Start()
    {
        SoundManager.Instance.Play(torchSound);
    }
}
