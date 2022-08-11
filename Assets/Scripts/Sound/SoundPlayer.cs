using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class SoundPlayer : MonoBehaviour
{
    [SerializeField] private string soundName;
    public AudioClip[] audioClipList;

    /// <summary>
    /// Clip To Sound Data
    /// </summary>
    /// <param name="clip">사용할 클립</param>
    /// <param name="volumn">설정할 볼륨</param>
    /// <param name="loop">반복 여부</param>
    /// <param name="name">클립 이름</param>
    /// <returns>Sound Data</returns>
    public SoundManager.SoundData ClipToSD(int index, float volumn = 1,bool isSE = true, bool loop = false, string name = "")
    {
        SoundManager.SoundData soundData = new SoundManager.SoundData();
        if (name.Equals(""))
        {
            soundData.name = audioClipList[index].name;
        }
        else
        {
            soundData.name = name;
        }
        soundData.clip = audioClipList[index]; 
        soundData.volume = volumn;
        soundData.loop = loop;
        soundData.isSE = isSE;
        soundData.usingSource = null;

        return soundData;
    }
    /// <summary>
    /// Clip To Sound Data
    /// </summary>
    /// <param name="clip">사용할 클립</param>
    /// <param name="volumn">설정할 볼륨</param>
    /// <param name="loop">반복 여부</param>
    /// <param name="name">클립 이름</param>
    /// <returns>Sound Data</returns>
    public List<SoundManager.SoundData> ClipsToSDList(float volumn = 1, bool isSE = true, bool loop = false, string name = "")
    {
        List<SoundManager.SoundData> soundDatas = new List<SoundManager.SoundData>();
        for (int i = 0; i < audioClipList.Length; i++)
        {
            SoundManager.SoundData soundData = new SoundManager.SoundData();
            if (name.Equals(""))
            {
                soundData.name = audioClipList[i].name;
            }
            else
            {
                soundData.name = name;
            }
            soundData.clip = audioClipList[i];
            soundData.volume = volumn;
            soundData.loop = loop;
            soundData.isSE = isSE;
            soundData.usingSource = null;
            soundDatas.Add(soundData);
        }

        return soundDatas;
    }
    /// <summary>
    /// RandomCyclePlay()를 단일 Sound Data로 사용하기 위해 단일 SoundData를 리스트로 바꿔주는 함수
    /// </summary>
    /// <param name="data">단일 Sound Data</param>
    /// <returns>리스트</returns>
    public List<SoundManager.SoundData> SingleSDToList(SoundManager.SoundData data)
    {
        List<SoundManager.SoundData> list = new List<SoundManager.SoundData>();
        list.Add(data);
        return list;
    }
}
