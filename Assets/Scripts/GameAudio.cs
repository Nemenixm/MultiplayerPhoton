using UnityEngine;

namespace ReactorDuo
{
    public class GameAudio : MonoBehaviour
    {
        private static GameAudio instance;
        private AudioSource audioSource;
        private AudioClip jumpSound, pickupSound, leverSound, depositSound, winSound;

        public static void Create(Transform parent)
        {
            if (instance != null) return;
            GameObject go = new GameObject("Sonidos retro sintetizados");
            go.transform.SetParent(parent, false);
            instance = go.AddComponent<GameAudio>();
        }

        private void Awake()
        {
            instance = this;
            audioSource = gameObject.AddComponent<AudioSource>();
            audioSource.playOnAwake = false;
            audioSource.volume = 0.30f;
            jumpSound = Tone(310, 460, 0.13f);
            pickupSound = Tone(610, 820, 0.15f);
            leverSound = Tone(270, 150, 0.23f);
            depositSound = Tone(440, 900, 0.26f);
            winSound = Tone(510, 1040, 0.58f);
        }

        private AudioClip Tone(float startHz, float endHz, float duration)
        {
            const int sampleRate = 22050;
            int samples = Mathf.RoundToInt(sampleRate * duration);
            float[] data = new float[samples];
            float phase = 0;
            for (int i = 0; i < samples; i++)
            {
                float t = i / (float)samples;
                float frequency = Mathf.Lerp(startHz, endHz, t);
                phase += frequency * 2f * Mathf.PI / sampleRate;
                float decay = Mathf.Pow(1f - t, 1.8f);
                data[i] = Mathf.Sin(phase) * decay * 0.65f;
            }
            AudioClip clip = AudioClip.Create("Arcade" + startHz, samples, 1, sampleRate, false);
            clip.SetData(data, 0);
            return clip;
        }

        private void Sound(AudioClip clip)
        {
            if (audioSource != null && clip != null) audioSource.PlayOneShot(clip);
        }

        public static void PlayJump() { if (instance != null) instance.Sound(instance.jumpSound); }
        public static void PlayPickup() { if (instance != null) instance.Sound(instance.pickupSound); }
        public static void PlayLever() { if (instance != null) instance.Sound(instance.leverSound); }
        public static void PlayDeposit() { if (instance != null) instance.Sound(instance.depositSound); }
        public static void PlayWin() { if (instance != null) instance.Sound(instance.winSound); }
    }
}
