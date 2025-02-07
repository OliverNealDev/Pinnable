using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;

public class MusicManagerScript : MonoBehaviour
{
    public GameObject Song;

    [SerializeField] private float MaxVolume;
    [SerializeField] private float VolumeChangeRate;

    public float MusicVolume;
    public bool SongTriggered;

    // Start is called before the first frame update
    void Start()
    {
        SongTriggered = true;

        Song.GetComponent<AudioSource>().volume = 0; // Mutes song so that it can increase gradually in volume to prevent it being harsh
    }

    // Update is called once per frame
    void Update()
    {
        if (PlayerController.playercontroller.PlayerHealth < 1) // Stops music when player dies
        {
            Song.GetComponent<AudioSource>().Stop();
        }
        MusicVolume = Song.GetComponent<AudioSource>().volume;

        if (SongTriggered)
        {
            if (!Song.GetComponent<AudioSource>().isPlaying) // Starts playing the song before fading volume up
            {
                Song.GetComponent<AudioSource>().Play();
                Song.GetComponent<AudioSource>().volume = 0;
                MaxVolume = MaxVolume * DataPersister.script.MusicVolume;
            }
            else if (Song.GetComponent<AudioSource>().volume < MaxVolume)
            {
                Song.GetComponent<AudioSource>().volume += VolumeChangeRate * Time.deltaTime; // Fades song in
            }
            else
            {
                Song.GetComponent<AudioSource>().volume = MaxVolume; // Calibrates volume to the exact max volume
                SongTriggered = false;
            }
        }
        
    }
}
