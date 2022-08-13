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
    public SoundManager.SoundData ClipToSD(int index, GameObject targetObj, bool willBeDestroyed = false, float volumn = 1,bool isSE = true, bool loop = false, string name = "")
    {
        return SoundManager.Instance.ClipToSD(audioClipList[index], targetObj, willBeDestroyed, volumn, isSE, loop, name);
    }
    /// <summary>
    /// Clip To Sound Data
    /// </summary>
    /// <param name="clip">사용할 클립</param>
    /// <param name="volumn">설정할 볼륨</param>
    /// <param name="loop">반복 여부</param>
    /// <param name="name">클립 이름</param>
    /// <returns>Sound Data</returns>
    public List<SoundManager.SoundData> ClipsToSDList(GameObject targetObj, bool willBeDestroyed = false, float volumn = 1, bool isSE = true, bool loop = false, string name = "")
    {
        List<SoundManager.SoundData> soundDatas = new List<SoundManager.SoundData>();
        for (int i = 0; i < audioClipList.Length; i++)
        {
            soundDatas.Add(SoundManager.Instance.ClipToSD(audioClipList[i], targetObj, willBeDestroyed, volumn, isSE, loop, name));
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
