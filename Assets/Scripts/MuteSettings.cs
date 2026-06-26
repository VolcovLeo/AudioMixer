using UnityEngine;

public sealed class MuteSettings : MonoBehaviour
{
    private bool _isMuted;

    public void ToggleMute()
    {
        _isMuted = !_isMuted;

        AudioListener.volume = _isMuted ? 0f : 1f;
    }
}
