using UnityEngine;
using UnityEngine.UI;
using TwoDesperados.UI;

public class SettingsManager : MonoBehaviour
{
    [Header("UI Toggles")]
    public Toggle musicToggle;
    public Toggle sfxToggle;

    private void OnEnable()
    {
        if (AudioManager.Instance != null)
        {
            musicToggle.isOn = !AudioManager.Instance.musicSource.mute;
            sfxToggle.isOn = !AudioManager.Instance.sfxSource.mute;
        }
    }

    public void OnMusicToggleChanged(bool isOn)
    {
        AudioManager.Instance.ToggleMusic(isOn);
        AudioManager.Instance.PlayButtonClick();
    }

    public void OnSfxToggleChanged(bool isOn)
    {
        AudioManager.Instance.ToggleSFX(isOn);
        AudioManager.Instance.PlayButtonClick();
    }
}
