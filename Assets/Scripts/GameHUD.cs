using UnityEngine;

namespace ReactorDuo
{
    public class GameHUD : MonoBehaviour
    {
        private GUIStyle title;
        private GUIStyle sub;
        private GUIStyle small;
        private GUIStyle center;
        private GUIStyle large;
        private GUIStyle huge;
        private int lastSize;

        private static void Solid(Rect rect, Color color)
        {
            Color before = GUI.color;
            GUI.color = color;
            GUI.DrawTexture(rect, Texture2D.whiteTexture);
            GUI.color = before;
        }

        private void EnsureStyles(int screenHeight)
        {
            if (title != null && lastSize == screenHeight) return;
            lastSize = screenHeight;
            float k = Mathf.Clamp(screenHeight / 900f, 0.65f, 1.55f);
            title = Make(29, FontStyle.Bold, TextAnchor.MiddleLeft, Art2D.RGB(240, 250, 255), k);
            sub = Make(18, FontStyle.Normal, TextAnchor.MiddleLeft, Art2D.RGB(157, 188, 216), k);
            small = Make(17, FontStyle.Normal, TextAnchor.MiddleLeft, Art2D.RGB(226, 240, 248), k);
            center = Make(18, FontStyle.Bold, TextAnchor.MiddleCenter, Color.white, k);
            large = Make(29, FontStyle.Bold, TextAnchor.MiddleCenter, Art2D.RGB(255, 228, 140), k);
            huge = Make(50, FontStyle.Bold, TextAnchor.MiddleCenter, Color.white, k);
        }

        private GUIStyle Make(int fontSize, FontStyle weight, TextAnchor align, Color color, float scale)
        {
            GUIStyle style = new GUIStyle(GUI.skin.label);
            style.fontSize = Mathf.RoundToInt(fontSize * scale);
            style.fontStyle = weight;
            style.normal.textColor = color;
            style.alignment = align;
            style.wordWrap = true;
            return style;
        }

        private void OnGUI()
        {
            GameDirector game = GameDirector.Instance;
            if (game == null) return;
            EnsureStyles(Screen.height);
            float s = Mathf.Clamp(Screen.height / 900f, 0.65f, 1.55f);
            float W = Screen.width;
            float H = Screen.height;

            Solid(new Rect(0, 0, W, 97 * s), Art2D.RGB(9, 19, 39, 242));
            Solid(new Rect(0, 95 * s, W, 2 * s), Art2D.RGB(56, 178, 192, 80));
            GUI.Label(new Rect(25 * s, 9 * s, 340 * s, 43 * s), "REACTOR DUO", title);
            GUI.Label(new Rect(26 * s, 49 * s, 430 * s, 28 * s), "MISION COOPERATIVA  /  2 JUGADORES", sub);

            float barX = W * 0.485f - 135 * s;
            GUI.Label(new Rect(barX, 6 * s, 275 * s, 27 * s), "BATERIAS ENTREGADAS", center);
            for (int i = 0; i < GameDirector.CellCount; i++)
            {
                Color c = i < game.DeliveredCount ? Art2D.RGB(255, 213, 104) : Art2D.RGB(53, 74, 103);
                Solid(new Rect(barX + i * 66 * s, 40 * s, 53 * s, 18 * s), c);
            }
            GUI.Label(new Rect(barX, 60 * s, 264 * s, 30 * s), game.DeliveredCount + " / 4", center);

            float right = W - 302 * s;
            GUI.Label(new Rect(right, 8 * s, 280 * s, 30 * s), "J1  A D / W / F", small);
            GUI.Label(new Rect(right, 38 * s, 280 * s, 30 * s), "J2  FLECHAS / SHIFT", small);
            GUI.Label(new Rect(right, 67 * s, 280 * s, 24 * s),
                game.ExternalAuthority ? "MODO ONLINE" : "R  REINICIAR", sub);

            float hintWidth = Mathf.Min(W - 44 * s, 840 * s);
            float hx = (W - hintWidth) / 2f;
            Solid(new Rect(hx, H - 77 * s, hintWidth, 55 * s), Art2D.RGB(9, 20, 40, 226));
            Solid(new Rect(hx, H - 77 * s, 5 * s, 55 * s), Art2D.RGB(81, 224, 215));
            GUI.Label(new Rect(hx + 18 * s, H - 70 * s, hintWidth - 36 * s, 41 * s), game.Hint, center);

            if (game.GateIsOpen)
            {
                Solid(new Rect(W / 2f - 127 * s, 113 * s, 254 * s, 44 * s), Art2D.RGB(18, 80, 92, 236));
                GUI.Label(new Rect(W / 2f - 127 * s, 113 * s, 254 * s, 44 * s),
                    "PUERTA  " + game.GateRemaining.ToString("0.0") + " s", center);
            }
            else
            {
                GUI.Label(new Rect(W / 2f - 170 * s, 111 * s, 340 * s, 34 * s),
                    "PUERTA CERRADA", center);
            }

            if (game.HasWon)
            {
                Solid(new Rect(0, 0, W, H), Art2D.RGB(5, 10, 25, 212));
                float boxWidth = Mathf.Min(W - 25 * s, 720 * s);
                float x = (W - boxWidth) / 2;
                Solid(new Rect(x, H * 0.3f, boxWidth, 275 * s), Art2D.RGB(22, 49, 73, 248));
                Solid(new Rect(x, H * 0.3f, boxWidth, 6 * s), Art2D.RGB(83, 230, 185));
                GUI.Label(new Rect(x + 10 * s, H * 0.33f, boxWidth - 20 * s, 90 * s), "MISION COMPLETADA", huge);
                GUI.Label(new Rect(x + 20 * s, H * 0.45f, boxWidth - 40 * s, 67 * s), "4 / 4 BATERIAS CONECTADAS", large);
                GUI.Label(new Rect(x + 20 * s, H * 0.54f, boxWidth - 40 * s, 45 * s),
                    game.ExternalAuthority ? "El reactor vuelve a funcionar" : "Pulsa R para jugar otra vez", center);
            }
        }
    }
}
