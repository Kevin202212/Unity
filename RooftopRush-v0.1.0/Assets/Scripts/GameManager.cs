using System.Collections.Generic;
using UnityEngine;

namespace RooftopRush
{
    public class GameManager : MonoBehaviour
    {
        public enum GameState { Ready, Running, GameOver }

        public static GameManager Instance { get; private set; }

        public GameState State = GameState.Ready;
        public float Distance;
        public int Coins;
        public int CoinScore;
        public float Speed = 9f;
        public int Best;
        public int Combo;
        public float MagnetTimer;
        public string Version = "0.1.0";

        public readonly List<int> TopScores = new List<int>();
        public System.Action OnStateChanged;

        public int Score { get { return Mathf.FloorToInt(Distance) + CoinScore; } }
        public float SpeedFactor { get { return Mathf.Clamp01((Speed - 9f) / 12f); } }
        public int Multiplier { get { return 1 + Mathf.Min(4, Combo / 5); } }
        public bool MagnetActive { get { return MagnetTimer > 0f; } }

        void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(this);
                return;
            }
            Instance = this;
            Best = PlayerPrefs.GetInt("RooftopRush.Best", 0);
            string raw = PlayerPrefs.GetString("RooftopRush.Top", "");
            if (!string.IsNullOrEmpty(raw))
            {
                string[] parts = raw.Split(',');
                for (int i = 0; i < parts.Length; i++)
                {
                    int value;
                    if (int.TryParse(parts[i], out value)) TopScores.Add(value);
                }
            }
            TopScores.Sort((a, b) => b.CompareTo(a));
            while (TopScores.Count > 5) TopScores.RemoveAt(TopScores.Count - 1);
        }

        public void StartRun()
        {
            Distance = 0f;
            Coins = 0;
            CoinScore = 0;
            Combo = 0;
            MagnetTimer = 0f;
            Speed = 9f;
            State = GameState.Running;
            if (OnStateChanged != null) OnStateChanged();
        }

        public void GameOver()
        {
            if (State != GameState.Running) return;
            State = GameState.GameOver;
            int final = Score;
            if (final > Best)
            {
                Best = final;
                PlayerPrefs.SetInt("RooftopRush.Best", Best);
            }
            TopScores.Add(final);
            TopScores.Sort((a, b) => b.CompareTo(a));
            while (TopScores.Count > 5) TopScores.RemoveAt(TopScores.Count - 1);
            PlayerPrefs.SetString("RooftopRush.Top", string.Join(",", TopScores));
            PlayerPrefs.Save();
            if (OnStateChanged != null) OnStateChanged();
        }

        public void AddCoin()
        {
            Coins++;
            CoinScore += 10 * Multiplier;
            Combo++;
            if (AudioManager.Instance != null) AudioManager.Instance.PlayCoin(Combo);
        }

        public void BreakCombo()
        {
            Combo = 0;
        }

        public void GiveMagnet()
        {
            MagnetTimer = 6f;
            if (AudioManager.Instance != null) AudioManager.Instance.PlayMagnet();
        }

        void Update()
        {
            if (State != GameState.Running) return;
            Distance += Speed * Time.deltaTime;
            Speed = Mathf.Min(21f, Speed + Time.deltaTime * 0.32f);
            if (MagnetTimer > 0f)
            {
                MagnetTimer -= Time.deltaTime;
                if (MagnetTimer < 0f) MagnetTimer = 0f;
            }
        }
    }
}
