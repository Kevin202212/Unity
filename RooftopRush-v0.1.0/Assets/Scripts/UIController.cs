using UnityEngine;

namespace RooftopRush
{
    public class UIController : MonoBehaviour
    {
        GUIStyle titleStyle;
        GUIStyle subtitleStyle;
        GUIStyle bodyStyle;
        GUIStyle hudStyle;
        GUIStyle hudSmallStyle;
        GUIStyle accentStyle;
        GUIStyle buttonStyle;
        Texture2D white;
        Texture2D warm;
        Texture2D stripe;
        Font uiFont;

        void Awake()
        {
            white = MakeTexture(Color.white);
            warm = MakeTexture(ProceduralArt.Warm);
            stripe = MakeTexture(ProceduralArt.Stripe);
            uiFont = Font.CreateDynamicFontFromOSFont(
                new[] { "Microsoft YaHei", "Noto Sans CJK SC", "PingFang SC", "Arial" }, 32);

            titleStyle = NewStyle(64, TextAnchor.MiddleCenter, ProceduralArt.Warm, FontStyle.Bold);
            subtitleStyle = NewStyle(30, TextAnchor.MiddleCenter, ProceduralArt.Stripe, FontStyle.Normal);
            bodyStyle = NewStyle(24, TextAnchor.MiddleCenter, Color.white, FontStyle.Normal);
            hudStyle = NewStyle(30, TextAnchor.MiddleLeft, Color.white, FontStyle.Bold);
            hudSmallStyle = NewStyle(22, TextAnchor.MiddleLeft, ProceduralArt.Stripe, FontStyle.Normal);
            accentStyle = NewStyle(26, TextAnchor.MiddleRight, ProceduralArt.Cyan, FontStyle.Bold);

            buttonStyle = new GUIStyle(GUI.skin.button);
            buttonStyle.font = uiFont;
            buttonStyle.fontSize = 32;
            buttonStyle.normal.background = warm;
            buttonStyle.hover.background = stripe;
            buttonStyle.active.background = stripe;
            buttonStyle.normal.textColor = ProceduralArt.Dark;
            buttonStyle.hover.textColor = ProceduralArt.Dark;
            buttonStyle.active.textColor = ProceduralArt.Dark;
        }

        GUIStyle NewStyle(int size, TextAnchor anchor, Color color, FontStyle fontStyle)
        {
            var style = new GUIStyle(GUI.skin.label);
            style.font = uiFont;
            style.fontSize = size;
            style.alignment = anchor;
            style.fontStyle = fontStyle;
            style.normal.textColor = color;
            style.wordWrap = true;
            return style;
        }

        static Texture2D MakeTexture(Color color)
        {
            var texture = new Texture2D(1, 1);
            texture.SetPixel(0, 0, color);
            texture.Apply();
            return texture;
        }

        void OnGUI()
        {
            GameManager gm = GameManager.Instance;
            if (gm == null) return;

            float scale = Mathf.Clamp(Screen.width / 1080f, 0.6f, 1.7f);
            GUI.matrix = Matrix4x4.Scale(new Vector3(scale, scale, 1f));
            float width = Screen.width / scale;
            float height = Screen.height / scale;

            if (gm.State == GameManager.GameState.Running) DrawHud(gm, width, height);
            else DrawOverlay(gm, width, height);
        }

        void DrawHud(GameManager gm, float width, float height)
        {
            GUI.color = new Color(0f, 0f, 0f, 0.4f);
            GUI.DrawTexture(new Rect(18f, 18f, 360f, 138f), white);
            GUI.color = Color.white;
            GUI.Label(new Rect(36f, 24f, 330f, 44f), "距离 " + Mathf.FloorToInt(gm.Distance) + " m", hudStyle);
            GUI.Label(new Rect(36f, 68f, 330f, 36f), "小费 " + gm.Coins + "   最佳 " + gm.Best, hudSmallStyle);
            GUI.Label(new Rect(36f, 108f, 330f, 36f), "连击 x" + gm.Multiplier + "  (" + gm.Combo + ")", hudSmallStyle);

            GUI.Label(new Rect(width - 270f, 24f, 250f, 44f), "得分 " + gm.Score, hudStyle);
            if (PlayerController.Instance != null && PlayerController.Instance.HasShield)
                GUI.Label(new Rect(width - 270f, 68f, 250f, 36f), "保温箱已就位", accentStyle);
            if (gm.MagnetActive)
                GUI.Label(new Rect(width - 270f, 106f, 250f, 36f), "磁吸 " + gm.MagnetTimer.ToString("0.0") + "s", accentStyle);

            GUI.Label(new Rect(24f, height - 42f, 260f, 30f), "夜班送达  v" + gm.Version, hudSmallStyle);
        }

        void DrawOverlay(GameManager gm, float width, float height)
        {
            GUI.color = new Color(0f, 0f, 0f, 0.68f);
            GUI.DrawTexture(new Rect(0f, 0f, width, height), white);
            GUI.color = Color.white;

            float centerY = height * 0.26f;
            if (gm.State == GameManager.GameState.Ready)
            {
                GUI.Label(new Rect(0f, centerY - 40f, width, 90f), "夜班送达", titleStyle);
                GUI.Label(new Rect(0f, centerY + 56f, width, 50f), "23:47，最后一单。", subtitleStyle);
                GUI.Label(new Rect(0f, centerY + 118f, width, 44f), "左右滑动换道 · 上滑跳跃 · 下滑滑铲", bodyStyle);
                GUI.Label(new Rect(0f, centerY + 160f, width, 44f), "连击加成 · 磁吸小费 · 保温箱护盾", bodyStyle);
                GUI.Label(new Rect(0f, centerY + 202f, width, 44f), "键盘 A / D 换道 · 空格跳 · S 滑铲", bodyStyle);
                if (GUI.Button(new Rect(width * 0.5f - 150f, centerY + 282f, 300f, 78f), "开始送达", buttonStyle))
                    Restart(gm);
                GUI.Label(new Rect(0f, height - 52f, width, 34f), "v" + gm.Version + "  ·  2026 增强版", bodyStyle);
            }
            else
            {
                GUI.Label(new Rect(0f, centerY - 40f, width, 90f), "汤凉了", titleStyle);
                GUI.Label(new Rect(0f, centerY + 52f, width, 50f), "得分 " + gm.Score + "  ·  最佳 " + gm.Best, subtitleStyle);
                GUI.Label(new Rect(0f, centerY + 106f, width, 44f),
                    "距离 " + Mathf.FloorToInt(gm.Distance) + " m · 小费 " + gm.Coins + " · 最高连击 x" + gm.Multiplier, bodyStyle);

                GUI.Label(new Rect(0f, centerY + 168f, width, 40f), "本地排行榜", subtitleStyle);
                for (int i = 0; i < gm.TopScores.Count; i++)
                {
                    GUI.Label(new Rect(0f, centerY + 210f + i * 34f, width, 32f),
                        (i + 1) + ".  " + gm.TopScores[i], bodyStyle);
                }
                float buttonY = centerY + 232f + gm.TopScores.Count * 34f;
                if (GUI.Button(new Rect(width * 0.5f - 150f, buttonY, 300f, 76f), "再跑一趟", buttonStyle))
                    Restart(gm);
            }
        }

        void Restart(GameManager gm)
        {
            if (PlayerController.Instance != null) PlayerController.Instance.ResetRun();
            if (TrackSpawner.Instance != null) TrackSpawner.Instance.ResetAll();
            gm.StartRun();
            if (AudioManager.Instance != null) AudioManager.Instance.PlayStart();
        }
    }
}
