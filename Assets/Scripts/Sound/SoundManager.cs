using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SoundManager 
{
    private AudioSource bgmSource;  //±≥æ∞“Ù¿÷

    private Dictionary<string, AudioClip> clips;    //“Ù∆µª∫¥Ê◊÷µ‰

    public SoundManager()
    {
        clips = new Dictionary<string, AudioClip>();
        bgmSource = GameObject.Find("game").GetComponent<AudioSource>();
    }

    public void PlayBGM(string res)
    {
        //√ª”–µ±«∞“Ù∆µ
        if(clips.ContainsKey(res) == false)
        {
            //º”‘ÿ“Ù∆µ
            AudioClip clip = Resources.Load<AudioClip>($"Sounds/{res}");
            clips.Add(res, clip);
        }

        bgmSource.clip = clips[res];
        bgmSource.Play();
    }
}
