using UnityEngine;
using TwoDesperados.Core;

namespace TwoDesperados.UI
{
    public class AudioManager : MonoBehaviour
    {
        public static AudioManager Instance;

        [Header("Audio Sources")]
        public AudioSource musicSource;
        public AudioSource sfxSource;

        [Header("Audio Clips")]
        public AudioClip backgroundMusic;
        public AudioClip buttonClick;
        public AudioClip placementSFX;
        public AudioClip winSFX;
        public AudioClip popupSFX;

        [Header("Data")]
        public GameDataSO gameData;

        private void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
                DontDestroyOnLoad(gameObject);
            }
            else
            {
                Destroy(gameObject);
            }
        }

        private void Start()
        {
            GameDataPersistence.Load(gameData);
            ApplySettings();
            PlayMusic(backgroundMusic);
        }

        private void ApplySettings()
        {
            musicSource.mute = !gameData.isMusicOn;
            sfxSource.mute = !gameData.isSfxOn;
        }

        public void PlayMusic(AudioClip clip)
        {
            if (clip == null) return;
            musicSource.clip = clip;
            musicSource.loop = true;
            musicSource.Play();
        }

        public void PlayButtonClick() => sfxSource.PlayOneShot(buttonClick);
        public void PlayPlacement() => sfxSource.PlayOneShot(placementSFX);
        public void PlayWin() => sfxSource.PlayOneShot(winSFX);
        public void PlayPopup() => sfxSource.PlayOneShot(popupSFX);

        public void ToggleMusic(bool state)
        {
            musicSource.mute = !state;
            gameData.isMusicOn = state;
            GameDataPersistence.Save(gameData);
        }

        public void ToggleSFX(bool state)
        {
            sfxSource.mute = !state;
            gameData.isSfxOn = state;
            GameDataPersistence.Save(gameData);
        }
    }
}
