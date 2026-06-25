using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

public class AudioSettings : MonoBehaviour
{
    private const float MinVolumeInput = 0.0001f;
    private const float DefaultSliderValue = 0.5f;

    [SerializeField] private AudioMixer audioMixer;

    [SerializeField] private Slider masterSlider;
    [SerializeField] private Slider effectsSlider;
    [SerializeField] private Slider musicSlider;

    private bool isMuted;

    private void OnEnable()
    {
        masterSlider.onValueChanged.AddListener(SetMasterVolume);
        effectsSlider.onValueChanged.AddListener(SetEffectsVolume);
        musicSlider.onValueChanged.AddListener(SetMusicVolume);
    }

    private void Start()
    {
        InitializeSliders();
        ApplyAllVolumes();
    }

    private void OnDisable()
    {
        masterSlider.onValueChanged.RemoveListener(SetMasterVolume);
        effectsSlider.onValueChanged.RemoveListener(SetEffectsVolume);
        musicSlider.onValueChanged.RemoveListener(SetMusicVolume);
    }

    private void InitializeSliders()
    {
        masterSlider.value = DefaultSliderValue;
        effectsSlider.value = DefaultSliderValue;
        musicSlider.value = DefaultSliderValue;
    }

    private void ApplyAllVolumes()
    {
        SetMasterVolume(masterSlider.value);
        SetEffectsVolume(effectsSlider.value);
        SetMusicVolume(musicSlider.value);
    }

    public void SetMasterVolume(float value)
    {
        SetMixerVolume("MasterVolume", value);
    }

    public void SetEffectsVolume(float value)
    {
        SetMixerVolume("ExplosionVolume", value);
        SetMixerVolume("DoorVolume", value);
        SetMixerVolume("WaterVolume", value);
    }

    public void SetMusicVolume(float value)
    {
        SetMixerVolume("MusicVolume", value);
    }

    private void SetMixerVolume(string parameterName, float value)
    {
        float decibels = ConvertToDecibels(value);

        audioMixer.SetFloat(parameterName, decibels);
    }

    private float ConvertToDecibels(float value)
    {
        float clampedValue = Mathf.Max(value, MinVolumeInput);

        return Mathf.Log10(clampedValue) * 20f;
    }

    public void ToggleMute()
    {
        isMuted = !isMuted;

        AudioListener.volume = isMuted ? 0f : 1f;
    }
}