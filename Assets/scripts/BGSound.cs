using UnityEngine;
using System.Collections;

public class BGSound : MonoBehaviour
{
    private AudioSource _audio;
    void Start()
    {
        _audio = GetComponent<AudioSource>();
        StartCoroutine(SoundBack());
    }

    IEnumerator SoundBack()
    {
        while (true)
        {
            _audio.Play();
            yield return new WaitForSeconds(_audio.clip.length);
        }
    }

}
