using UnityEngine;

namespace Quest
{
    /// <summary>Sounds made in code, so there are no audio files to download.</summary>
    public class Sounds
    {
        const int Rate = 22050;
        readonly AudioSource source;
        readonly AudioClip crash, thud, right, wrong;

        public bool Muted { get => source.mute; set => source.mute = value; }

        public Sounds(GameObject host)
        {
            source = host.AddComponent<AudioSource>();
            source.playOnAwake = false;
            crash = Noise("Crash", 0.9f, 0.35f);
            thud = Noise("Thud", 0.35f, 0.07f);
            right = Notes("Right", 523, 659, 784);
            wrong = Notes("Wrong", 294, 233);
        }

        public void Bang(bool soft) => source.PlayOneShot(soft ? thud : crash, 0.7f);
        public void Chime(bool ok) => source.PlayOneShot(ok ? right : wrong, 0.6f);

        /// <summary>Fading noise. A lower brightness gives a duller thud.</summary>
        static AudioClip Noise(string name, float seconds, float brightness)
        {
            var random = new System.Random(3);
            var data = new float[(int)(Rate * seconds)];
            float low = 0, peak = 0.01f;
            for (int i = 0; i < data.Length; i++)
            {
                low += ((float)random.NextDouble() * 2 - 1 - low) * brightness;
                data[i] = low * Mathf.Pow(1 - (float)i / data.Length, 3);
                peak = Mathf.Max(peak, Mathf.Abs(data[i]));
            }
            for (int i = 0; i < data.Length; i++) data[i] *= 0.9f / peak;
            return Clip(name, data);
        }

        static AudioClip Notes(string name, params float[] pitches)
        {
            const float gap = 0.13f, hold = 0.35f;
            var data = new float[(int)(Rate * (gap * pitches.Length + hold))];
            for (int n = 0; n < pitches.Length; n++)
                for (int i = 0; i < Rate * hold; i++)
                {
                    float t = (float)i / Rate, wave = Mathf.PingPong(t * pitches[n] * 2, 1) * 2 - 1;
                    data[(int)(n * gap * Rate) + i] += wave * 0.3f * Mathf.Exp(-t * 11) * Mathf.Min(1, t * 200);
                }
            return Clip(name, data);
        }

        static AudioClip Clip(string name, float[] data)
        {
            var clip = AudioClip.Create(name, data.Length, 1, Rate, false);
            clip.SetData(data, 0);
            return clip;
        }
    }
}
