using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MenegerDzwieku : MonoBehaviour
{
    public static MenegerDzwieku instance;
    public AudioSource source;

    private void Awake()
    {
        instance = this;
        source = GetComponent<AudioSource>();
    }
    public void MuzyczkaGlowna(AudioClip _sound)
    {
        source.PlayOneShot(_sound);
    }
}
