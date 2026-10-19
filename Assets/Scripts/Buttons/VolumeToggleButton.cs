using UnityEngine;
using UnityEngine.UI;

public class VolumeToggleButton : MonoBehaviour
{
    [SerializeField] private GameObject _soundIcon;
    [SerializeField] private GameObject _muteIcon;

    private AudioSource _audioSource;

    void Start()
    {
        _audioSource = FindAnyObjectByType<AudioSource>();
        if (_audioSource != null)
        { SetMusic(!_audioSource.mute); }
        else
        {
            GetComponent<Button>().interactable = false;
        }
    }

    public void ToggleSound()
    {
        if (_soundIcon.activeSelf)
        {
            SetMusic(false);
        }
        else
        {
            SetMusic(true);
        }
    }

    private void SetMusic(bool startPlaying)
    {
        if (startPlaying)
        {
            // start music
            _soundIcon.SetActive(true);
            _muteIcon.SetActive(false);
            _audioSource.mute = false;

        }
        else
        {
            // mute music
            _soundIcon.SetActive(false);
            _muteIcon.SetActive(true);
            _audioSource.mute = true;
        }
    }
}
