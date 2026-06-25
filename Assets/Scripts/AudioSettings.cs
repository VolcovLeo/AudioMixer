using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

public class AudioSettings : MonoBehaviour
{
    public AudioMixer mixer;

    public Slider mainSlider;
    public Slider effectsSlider;
    public Slider backgroundSlider;

    private bool muted = false;

    private void Start()
    {
        mainSlider.onValueChanged.AddListener(SetMasterVolume);
        effectsSlider.onValueChanged.AddListener(SetEffectsVolume);
        backgroundSlider.onValueChanged.AddListener(SetMusicVolume);

        mainSlider.value = 0.5f;
        effectsSlider.value = 0.5f;
        backgroundSlider.value = 0.5f;

        SetMasterVolume(mainSlider.value);
        SetEffectsVolume(effectsSlider.value);
        SetMusicVolume(backgroundSlider.value);
    }

    public void SetMasterVolume(float value)
    {
        float volume = Mathf.Log10(Mathf.Max(value, 0.0001f)) * 20f;

        mixer.SetFloat("MasterVolume", volume);
    }

    public void SetEffectsVolume(float value)
    {
        float volume = Mathf.Log10(Mathf.Max(value, 0.0001f)) * 20f;

        mixer.SetFloat("ExplosionVolume", volume);
        mixer.SetFloat("DoorVolume", volume);
        mixer.SetFloat("WaterVolume", volume);
    }

    public void SetMusicVolume(float value)
    {
        float volume = Mathf.Log10(Mathf.Max(value, 0.0001f)) * 20f;

        mixer.SetFloat("MusicVolume", volume);
    }

    public void ToggleMute()
    {
        muted = !muted;

        AudioListener.volume = muted ? 0f : 1f;
    }
}