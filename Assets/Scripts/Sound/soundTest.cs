using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class soundTest : MonoBehaviour
{
    private List<SoundManager.SoundData> sounds;
    [SerializeField]private List<AudioClip> audioClipList;

    private void Start()
    {
        setSound();
        StartCoroutine("soundCoroutine");
    }

    public void setSound()
    {
        sounds = new List<SoundManager.SoundData>();
        SoundManager.SoundData soundData = new SoundManager.SoundData();
        soundData.name = "Drip1";
        soundData.volume = 1;
        soundData.clip = audioClipList[0];
        soundData.loop = false;

        sounds.Add(soundData);

        SoundManager.SoundData soundData1 = new SoundManager.SoundData();
        soundData1.name = "Drip2";
        soundData1.volume = 1;
        soundData1.clip = audioClipList[1];
        soundData1.loop = false;

        sounds.Add(soundData1);

        SoundManager.SoundData soundData2 = new SoundManager.SoundData();
        soundData2.name = "Drip2";
        soundData2.volume = 1;
        soundData2.clip = audioClipList[2];
        soundData2.loop = false;

        sounds.Add(soundData2);
    }

    IEnumerator soundCoroutine()
    {
        // play & stop Test
        DebugLogs.GameLog("Play/Stop Test Start");
        sounds[0].loop = true;
        SoundManager.Instance.Play(sounds[0]);

        yield return new WaitForSeconds(2f);

        SoundManager.Instance.Stop(sounds[0]);

        yield return new WaitForSeconds(1f);

        sounds[1].loop = true;
        SoundManager.Instance.Play(sounds[1]);

        yield return new WaitForSeconds(2f);

        SoundManager.Instance.Stop(sounds[1]);
        DebugLogs.GameLog("Play/Stop Test End");

        // Cycle Test
        DebugLogs.GameLog("Cycle Test Start");
        SoundManager.Range<float> range = new SoundManager.Range<float>(1f, 3f);
        List<SoundManager.SoundData> d1 = new List<SoundManager.SoundData>();
        List<SoundManager.SoundData> d2 = new List<SoundManager.SoundData>();
        List<SoundManager.SoundData> d3 = new List<SoundManager.SoundData>();
        d1.Add(sounds[0]);
        d2.Add(sounds[1]);
        d3.Add(sounds[2]);
        string k1 = SoundManager.Instance.RandomCyclePlay(d1, range, true);
        string k2 = SoundManager.Instance.RandomCyclePlay(d2, range, false);
        string k3 = SoundManager.Instance.RandomCyclePlay(d3, range, false);

        yield return new WaitForSeconds(10f);

        SoundManager.Instance.RandomCycleStop(k1);
        SoundManager.Instance.RandomCycleStop(k2);
        SoundManager.Instance.RandomCycleStop(k3);

        DebugLogs.GameLog("Cycle Test End");

        // RandomCycle Test
        DebugLogs.GameLog("Random Test Start");
        string key = SoundManager.Instance.RandomCyclePlay(sounds, range, false);

        yield return new WaitForSeconds(10f);

        SoundManager.Instance.RandomCycleStop(key);
        DebugLogs.GameLog("Random Test End");

        // MGE Test
        DebugLogs.GameLog("MGE Test Start");
        string mgeKey = SoundManager.Instance.RegisterMGEControl(sounds);

        for (int i = 0; i < 5; i++)
        {
            SoundManager.Instance.MGEPlay(mgeKey);

            yield return new WaitForSeconds(2f);
        }

        SoundManager.Instance.UnregisterationMGEControl(mgeKey);

        DebugLogs.GameLog("MGE Test End");
    }
}
