using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.UI;

public class Options : MonoBehaviour
{
    [SerializeField] private Slider MusicVolumeSlider;
    [SerializeField] private Slider SFXVolumeSlider;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (MusicVolumeSlider.value != DataPersister.script.MusicVolume)
        {
            MusicVolumeSlider.value = DataPersister.script.MusicVolume;
        }
        if (SFXVolumeSlider.value != DataPersister.script.SFXVolume)
        {
            SFXVolumeSlider.value = DataPersister.script.SFXVolume;
        }
    }

    public void MusicVolumeSliderOnValueChanged()
    {
        DataPersister.script.MusicVolume = MusicVolumeSlider.value;
    }
    public void SFXVolumeSliderOnValueChanged()
    {
        DataPersister.script.SFXVolume = SFXVolumeSlider.value;
    }
}
