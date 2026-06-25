using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

public sealed class AudioSettings : MonoBehaviour
{
    private const float MinSliderValue = 0.0001f;
    private const float DecibelMultiplier = 20f;
    private const float DefaultSliderValue = 0.5f;

    private const string MasterVolumeParameter = "MasterVolume";
    private const string ExplosionVolumeParameter = "ExplosionVolume";
    private const string DoorVolumeParameter = "DoorVolume";
    private const string WaterVolumeParameter = "WaterVolume";
    private const string MusicVolumeParameter = "MusicVolume";

    [SerializeField] private AudioMixer _mixer;

    [SerializeField] private Slider _mainSlider;
    [SerializeField] private Slider _effectsSlider;
    [SerializeField] private Slider _backgroundSlider;

    private bool _isMuted;

    private void OnEnable()
    {
        if (_mainSlider != null)
        {
            _mainSlider.onValueChanged.AddListener(SetMasterVolume);
        }

        if (_effectsSlider != null)
        {
            _effectsSlider.onValueChanged.AddListener(SetEffectsVolume);
        }

        if (_backgroundSlider != null)
        {
            _backgroundSlider.onValueChanged.AddListener(SetMusicVolume);
        }
    }

    private void Start()
    {
        _mainSlider.value = DefaultSliderValue;
        _effectsSlider.value = DefaultSliderValue;
        _backgroundSlider.value = DefaultSliderValue;

        ApplyCurrentSettings();
    }

    private void OnDisable()
    {
        if (_mainSlider != null)
        {
            _mainSlider.onValueChanged.RemoveListener(SetMasterVolume);
        }

        if (_effectsSlider != null)
        {
            _effectsSlider.onValueChanged.RemoveListener(SetEffectsVolume);
        }

        if (_backgroundSlider != null)
        {
            _backgroundSlider.onValueChanged.RemoveListener(SetMusicVolume);
        }
    }

    private void ApplyCurrentSettings()
    {
        SetMasterVolume(_mainSlider.value);
        SetEffectsVolume(_effectsSlider.value);
        SetMusicVolume(_backgroundSlider.value);
    }

    public void SetMasterVolume(float value)
    {
        SetVolume(MasterVolumeParameter, value);
    }

    public void SetEffectsVolume(float value)
    {
        SetVolume(ExplosionVolumeParameter, value);
        SetVolume(DoorVolumeParameter, value);
        SetVolume(WaterVolumeParameter, value);
    }

    public void SetMusicVolume(float value)
    {
        SetVolume(MusicVolumeParameter, value);
    }

    public void ToggleMute()
    {
        _isMuted = !_isMuted;

        AudioListener.volume = _isMuted ? 0f : 1f;
    }

    private void SetVolume(string parameterName, float value)
    {
        float decibels = Mathf.Log10(Mathf.Max(value, MinSliderValue)) * DecibelMultiplier;

        _mixer.SetFloat(parameterName, decibels);
    }
}