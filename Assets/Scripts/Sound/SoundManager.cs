using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SoundManager : MonoBehaviour
{
    public class SoundData
    {
        public string name;
        public AudioClip clip;
        public float volume;
        public bool loop;
    }

    public struct Range<T>
    {
        public T min;
        public T max;
    }

    public struct Timer
    {
        public float curTime;
        public float targetTime;
    }
    public class CycleData
    {
        public SoundData sound;
        public bool isRange;
        public Range<float> range;

        public Timer timer;
    }

    public class RandomData
    {
        public List<SoundData> sounds;
        public Range<int> range;
        public int prevValue = -1; // 이전 랜덤 선택 값
        public Timer timer;
    }
    
    private List<AudioSource> sources;
    private List<CycleData> cycles;
    private List<RandomData> randoms;
    [SerializeField] private GameObject audioSourceObj;

    private void Start()
    {
        sources = new List<AudioSource>();
        cycles = new List<CycleData>();
    }

    public bool Play(SoundData source)
    {
        AudioSource usingSource = null;
        if (source.clip != null)
        {
            int index;
            for(index = 0; index < sources.Count; index++)
            {
                if(sources[index] != null)
                {
                    if (!sources[index].isPlaying)
                    {
                        usingSource = sources[index];
                        break;
                    }
                }
            }
            if(usingSource == null)
            {
                usingSource = audioSourceObj.AddComponent<AudioSource>();
                sources.Add(usingSource);
            } 

            usingSource.clip = source.clip;
            usingSource.loop = source.loop;
            usingSource.volume = source.volume;
            source.name = "|" + index + "|" + source.name;
            usingSource.Play();
            return true;
        }
        return false;
    }
    public bool Stop(SoundData source)
    {
        AudioSource usingSource = null;
        if (source.clip != null)
        {
            int index;
            for (index = 0; index < sources.Count; index++)
            {
                if (sources[index] != null)
                {
                    if (sources[index].isPlaying)
                    {
                        usingSource = sources[index];
                        break;
                    }
                }
            }
            if (usingSource == null)
                return false;

            usingSource.Stop();
            return true;
        }
        return false;
    }

    public void CyclePlay(SoundData source, float minSec, float maxSec = 0)
    {
        source.loop = false;

        CycleData cycleData = new CycleData();
        cycleData.sound = source;
        cycleData.isRange = maxSec.Equals(0) ? false : true;
        cycleData.range.min = minSec;
        cycleData.range.max = maxSec;
        cycleData.timer.curTime = 0;

        cycles.Add(cycleData);
    }

    public bool CycleStop(SoundData source)
    {
        for(int i = 0; i < cycles.Count; i++)
        {
            if (cycles[i].sound.Equals(source))
            {
                cycles.RemoveAt(i);
                return true;
            }
        }
        return false;
    }

    private int RandomSelect(Range<int> range, int preValue)
    {
        int value;
        do
        {
            value = Random.Range(range.min, range.max);
        }
        while (value == preValue);

        return value; 
    }

    public void RandomPlay(List<SoundData> sounds)
    {
        for(int i = 0; i < sounds.Count; i++)
            sounds[i].loop = false;

        RandomData rndData = new RandomData();
        rndData.sounds = sounds;
        rndData.timer.curTime = 0;
        rndData.range.min = 0;
        rndData.range.max = sounds.Count - 1;

        randoms.Add(rndData);
    }

    private void Update()
    {
        for(int i = 0; i < cycles.Count; i++)
        {
            if(cycles[i].timer.curTime >= cycles[i].timer.targetTime)
            {
                cycles[i].timer.curTime = 0;
                cycles[i].timer.targetTime = Random.Range(cycles[i].range.min, cycles[i].range.max);
                Play(cycles[i].sound);
            }

            cycles[i].timer.curTime += Time.deltaTime;
        }

        for (int i = 0; i < randoms.Count; i++)
        {
            if (randoms[i].timer.curTime >= randoms[i].timer.targetTime)
            {
                randoms[i].timer.curTime = 0;
                int rnd = RandomSelect(randoms[i].range, randoms[i].prevValue);
                Play(randoms[i].sounds[rnd]);
                randoms[i].prevValue = rnd;
            }

            cycles[i].timer.curTime += Time.deltaTime;
        }
    }
}
