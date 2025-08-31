using UnityEngine;

namespace WatermelonGame.Audio
{
    /// <summary>
    /// Manages audio playback for the game.
    /// </summary>
    public class AudioManager : MonoBehaviour
    {
        [Header("Audio Sources")]
        [SerializeField] private AudioSource _sfxSource;
        [SerializeField] private AudioSource _musicSource;

        [Header("Audio Clips")]
        [SerializeField] private AudioClip _fruitDropSfx;
        [SerializeField] private AudioClip _fruitMergeSfx;
        [SerializeField] private AudioClip _gameOverSfx;
        [SerializeField] private AudioClip _backgroundMusic;

        [Header("Audio Settings")]
        [SerializeField] private float _sfxCooldown = 0.05f; // 50ms cooldown between SFX

        private static AudioManager _instance;
        private float _lastSfxTime = 0f;

        public static AudioManager Instance
        {
            get
            {
                if (_instance == null)
                {
                    _instance = Object.FindFirstObjectByType<AudioManager>();
                    if (_instance == null)
                    {
                        GameObject singleton = new GameObject("AudioManager");
                        _instance = singleton.AddComponent<AudioManager>();
                    }
                }
                return _instance;
            }
        }

        private void Awake()
        {
            // Ensure only one instance exists
            if (_instance == null)
            {
                _instance = this;
                DontDestroyOnLoad(gameObject);
            }
            else
            {
                Destroy(gameObject);
            }

            // Initialize audio sources if not assigned
            if (_sfxSource == null)
            {
                _sfxSource = gameObject.AddComponent<AudioSource>();
            }

            if (_musicSource == null)
            {
                _musicSource = gameObject.AddComponent<AudioSource>();
                _musicSource.loop = true;
            }
        }

        private void Start()
        {
            // Play background music if available
            if (_backgroundMusic != null)
            {
                PlayMusic(_backgroundMusic);
            }
        }

        /// <summary>
        /// Play a sound effect.
        /// </summary>
        /// <param name="clip">The audio clip to play.</param>
        /// <param name="volume">The volume to play the clip at (0.0 to 1.0).</param>
        public void PlaySfx(AudioClip clip, float volume = 1.0f)
        {
            Debug.Log($"PlaySfx called. Clip: {clip?.name}, SFX Source: {_sfxSource != null}, Last SFX Time: {_lastSfxTime}, Current Time: {Time.time}");
            if (clip != null && _sfxSource != null)
            {
                float currentTime = Time.time;
                
                // Check cooldown period to prevent overlapping SFX
                if (currentTime - _lastSfxTime < _sfxCooldown)
                {
                    Debug.Log($"SFX cooldown active. Time difference: {currentTime - _lastSfxTime}");
                    return;
                }
                
                Debug.Log("Playing SFX");
                _sfxSource.PlayOneShot(clip, volume);
                _lastSfxTime = currentTime;
            }
            else
            {
                Debug.LogError("Clip or SFX source is null");
            }
        }

        /// <summary>
        /// Play background music.
        /// </summary>
        /// <param name="clip">The audio clip to play.</param>
        /// <param name="volume">The volume to play the clip at (0.0 to 1.0).</param>
        public void PlayMusic(AudioClip clip, float volume = 1.0f)
        {
            if (clip != null && _musicSource != null)
            {
                _musicSource.clip = clip;
                _musicSource.volume = volume;
                _musicSource.Play();
            }
        }

        /// <summary>
        /// Play the fruit drop sound effect.
        /// </summary>
        public void PlayFruitDropSfx()
        {
            PlaySfx(_fruitDropSfx);
        }

        /// <summary>
        /// Play the fruit merge sound effect.
        /// </summary>
        public void PlayFruitMergeSfx()
        {
            PlaySfx(_fruitMergeSfx);
        }

        /// <summary>
        /// Play the game over sound effect.
        /// </summary>
        public void PlayGameOverSfx()
        {
            PlaySfx(_gameOverSfx);
        }

        /// <summary>
        /// Stop the background music.
        /// </summary>
        public void StopMusic()
        {
            if (_musicSource != null)
            {
                _musicSource.Stop();
            }
        }

        /// <summary>
        /// Set the volume for sound effects.
        /// </summary>
        /// <param name="volume">The volume level (0.0 to 1.0).</param>
        public void SetSfxVolume(float volume)
        {
            if (_sfxSource != null)
            {
                _sfxSource.volume = Mathf.Clamp01(volume);
            }
        }

        /// <summary>
        /// Set the volume for background music.
        /// </summary>
        /// <param name="volume">The volume level (0.0 to 1.0).</param>
        public void SetMusicVolume(float volume)
        {
            if (_musicSource != null)
            {
                _musicSource.volume = Mathf.Clamp01(volume);
            }
        }
    }
}