using UnityEngine;

namespace RooftopRush
{
    public class AudioManager : MonoBehaviour
    {
        public static AudioManager Instance;

        const int Rate = 22050;

        AudioSource musicSource;
        AudioSource effectSource;
        AudioClip coinClip;
        AudioClip jumpClip;
        AudioClip slideClip;
        AudioClip hitClip;
        AudioClip shieldClip;
        AudioClip magnetClip;
        AudioClip shieldBreakClip;
        AudioClip swipeClip;
        AudioClip startClip;

        void Awake()
        {
            Instance = this;

            musicSource = gameObject.AddComponent<AudioSource>();
            musicSource.loop = true;
            musicSource.volume = 0.26f;
            musicSource.playOnAwake = false;

            effectSource = gameObject.AddComponent<AudioSource>();
            effectSource.volume = 0.6f;
            effectSource.playOnAwake = false;

            musicSource.clip = BuildMusic();
            musicSource.Play();

            coinClip = BuildTone(880f, 0.12f, 0.45f);
            jumpClip = BuildSweep(320f, 720f, 0.18f, 0.4f);
            slideClip = BuildNoise(0.22f, 0.25f);
            hitClip = BuildSweep(180f, 60f, 0.35f, 0.55f);
            shieldClip = BuildChord(new[] { 523.25f, 659.25f, 783.99f }, 0.32f, 0.35f);
            magnetClip = BuildSweep(420f, 980f, 0.3f, 0.32f);
            shieldBreakClip = BuildNoise(0.3f, 0.45f);
            swipeClip = BuildTone(440f, 0.06f, 0.18f);
            startClip = BuildChord(new[] { 440f, 554.37f, 659.25f }, 0.25f, 0.35f);
        }

        public void PlayCoin(int combo)
        {
            if (effectSource == null || coinClip == null) return;
            effectSource.pitch = 1f + Mathf.Min(0.5f, combo * 0.02f);
            effectSource.PlayOneShot(coinClip);
            effectSource.pitch = 1f;
        }
        public void PlayJump() { Play(jumpClip); }
        public void PlaySlide() { Play(slideClip); }
        public void PlayHit() { Play(hitClip); }
        public void PlayShield() { Play(shieldClip); }
        public void PlayMagnet() { Play(magnetClip); }
        public void PlayShieldBreak() { Play(shieldBreakClip); }
        public void PlaySwipe() { Play(swipeClip); }
        public void PlayStart() { Play(startClip); }

        void Play(AudioClip clip)
        {
            if (effectSource != null && clip != null) effectSource.PlayOneShot(clip);
        }

        AudioClip BuildMusic()
        {
            int length = Rate * 8;
            float[] data = new float[length];
            float[] bass = { 110f, 110f, 130.81f, 98f, 110f, 110f, 146.83f, 130.81f,
                             87.31f, 87.31f, 110f, 98f, 110f, 130.81f, 98f, 110f };
            float[] melody = { 440f, 0f, 523.25f, 587.33f, 659.25f, 0f, 587.33f, 523.25f,
                               440f, 0f, 523.25f, 659.25f, 783.99f, 659.25f, 587.33f, 0f };

            for (int i = 0; i < 16; i++)
            {
                AddTone(data, bass[i], i * 0.5f, 0.46f, 0.16f);
                if (melody[i] > 0f) AddTone(data, melody[i], i * 0.5f, 0.4f, 0.085f);
                AddHat(data, i * 0.5f + 0.25f, 0.06f, 0.045f);
            }

            int fade = Rate / 12;
            for (int i = 0; i < fade; i++)
            {
                float factor = i / (float)fade;
                data[i] *= factor;
                data[length - 1 - i] *= factor;
            }
            return ToClip("NightShiftLoop", data);
        }

        static void AddTone(float[] data, float frequency, float start, float duration, float amplitude)
        {
            int offset = Mathf.RoundToInt(start * Rate);
            int count = Mathf.RoundToInt(duration * Rate);
            for (int i = 0; i < count; i++)
            {
                int index = offset + i;
                if (index < 0 || index >= data.Length) continue;
                float envelope = Mathf.Exp(-3f * i / (float)count);
                data[index] += Mathf.Sin(2f * Mathf.PI * frequency * i / Rate) * amplitude * envelope;
            }
        }

        static void AddHat(float[] data, float start, float duration, float amplitude)
        {
            int offset = Mathf.RoundToInt(start * Rate);
            int count = Mathf.RoundToInt(duration * Rate);
            float previous = 0f;
            for (int i = 0; i < count; i++)
            {
                int index = offset + i;
                if (index < 0 || index >= data.Length) continue;
                previous = Mathf.Lerp(previous, Random.Range(-1f, 1f), 0.5f);
                data[index] += previous * amplitude * Mathf.Exp(-8f * i / (float)count);
            }
        }

        static AudioClip BuildTone(float frequency, float duration, float amplitude)
        {
            int count = Mathf.RoundToInt(duration * Rate);
            float[] data = new float[count];
            AddTone(data, frequency, 0f, duration, amplitude);
            return ToClip("Tone", data);
        }

        static AudioClip BuildSweep(float from, float to, float duration, float amplitude)
        {
            int count = Mathf.RoundToInt(duration * Rate);
            float[] data = new float[count];
            float phase = 0f;
            for (int i = 0; i < count; i++)
            {
                float t = i / (float)count;
                phase += 2f * Mathf.PI * Mathf.Lerp(from, to, t) / Rate;
                data[i] = Mathf.Sin(phase) * amplitude * Mathf.Exp(-3f * t);
            }
            return ToClip("Sweep", data);
        }

        static AudioClip BuildNoise(float duration, float amplitude)
        {
            int count = Mathf.RoundToInt(duration * Rate);
            float[] data = new float[count];
            float previous = 0f;
            for (int i = 0; i < count; i++)
            {
                float t = i / (float)count;
                previous = Mathf.Lerp(previous, Random.Range(-1f, 1f), 0.35f);
                data[i] = previous * amplitude * Mathf.Exp(-4f * t);
            }
            return ToClip("Noise", data);
        }

        static AudioClip BuildChord(float[] frequencies, float duration, float amplitude)
        {
            int count = Mathf.RoundToInt(duration * Rate);
            float[] data = new float[count];
            for (int i = 0; i < count; i++)
            {
                float t = i / (float)count;
                float sum = 0f;
                for (int f = 0; f < frequencies.Length; f++)
                    sum += Mathf.Sin(2f * Mathf.PI * frequencies[f] * i / Rate);
                data[i] = sum / frequencies.Length * amplitude * Mathf.Exp(-2.6f * t);
            }
            return ToClip("Chord", data);
        }

        static AudioClip ToClip(string name, float[] data)
        {
            AudioClip clip = AudioClip.Create(name, data.Length, 1, Rate, false);
            clip.SetData(data, 0);
            return clip;
        }
    }
}
