using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

public sealed class AudioSettings : MonoBehaviour
{
    private const float MinSliderValue = 0.0001f;
    private const float DecibelMultiplier = 20f;
    private const float SilenceDecibels = -80f;

    [SerializeField] private AudioMixer _audioMixer;
    [SerializeField] private Slider _slider;
    [SerializeField] private string _parameterName;

    private void OnEnable()
    {
        if (_slider != null)
        {
            _slider.onValueChanged.AddListener(OnValueChanged);
        }
    }

    private void Start()
    {
        if (_slider != null && _audioMixer != null)
        {
            _slider.value = MinSliderValue;

            OnValueChanged(_slider.value);
        }
    }

    private void OnDisable()
    {
        if (_slider != null)
        {
            _slider.onValueChanged.RemoveListener(OnValueChanged);
        }
    }

    private void OnValueChanged(float value)
    {
        if (_audioMixer != null && !string.IsNullOrEmpty(_parameterName))
        {
            float volume;

            if (value <= 0f)
            {
                volume = SilenceDecibels;
            }
            else
            {
                volume = Mathf.Log10(value) * DecibelMultiplier;
            }

            _audioMixer.SetFloat(_parameterName, volume);
        }
    }
}