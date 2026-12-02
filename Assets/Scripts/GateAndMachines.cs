using UnityEngine;

namespace ReactorDuo
{
    public class GateController : MonoBehaviour
    {
        private BoxCollider2D wall;
        private SpriteRenderer beam;
        private SpriteRenderer glow;
        private bool isOpen;

        public void Build()
        {
            name = "BARRERA - Estado compartido Photon";
            glow = Art2D.Rect("Resplandor barrera", transform, Vector2.zero,
                new Vector2(0.85f, 7.4f), Art2D.RGB(53, 205, 240, 45), 7).GetComponent<SpriteRenderer>();
            beam = Art2D.Rect("Barrera energetica", transform, Vector2.zero,
                new Vector2(0.25f, 7.4f), Art2D.RGB(76, 236, 255, 190), 8).GetComponent<SpriteRenderer>();
            Art2D.Rect("Base inferior", transform, new Vector2(0, -3.75f), new Vector2(0.95f, 0.28f), Art2D.RGB(79, 102, 142), 10);
            Art2D.Rect("Base superior", transform, new Vector2(0, 3.75f), new Vector2(0.95f, 0.28f), Art2D.RGB(79, 102, 142), 10);
            wall = gameObject.AddComponent<BoxCollider2D>();
            wall.size = new Vector2(0.3f, 7.45f);
            wall.isTrigger = false;
            SetOpen(false);
        }

        public void SetOpen(bool opened)
        {
            isOpen = opened;
            if (wall != null) wall.enabled = !opened;
            if (beam != null) beam.color = opened ? Art2D.RGB(83, 240, 255, 25) : Art2D.RGB(80, 228, 255, 200);
            if (glow != null) glow.color = opened ? Art2D.RGB(40, 234, 220, 12) : Art2D.RGB(39, 213, 250, 50);
        }

        private void Update()
        {
            if (beam != null && !isOpen)
            {
                float alpha = Mathf.Lerp(155, 235, (Mathf.Sin(Time.time * 9f) + 1f) * 0.5f);
                beam.color = Art2D.RGB(69, 220, 245, (byte)alpha);
            }
        }
    }

    public class SwitchController : MonoBehaviour
    {
        private SpriteRenderer lamp;
        public void Build()
        {
            name = "PALANCA - Interactuar desde ambos jugadores";
            Art2D.Rect("Pedestal", transform, new Vector2(0, -0.21f), new Vector2(0.8f, 0.55f), Art2D.RGB(34, 57, 88), 10);
            Art2D.Rect("Panel", transform, new Vector2(0, -0.06f), new Vector2(0.62f, 0.37f), Art2D.RGB(87, 115, 149), 11);
            lamp = Art2D.Disc("Luz de encendido", transform, new Vector2(0, 0.09f), new Vector2(0.24f, 0.24f), Art2D.RGB(255, 109, 127), 12).GetComponent<SpriteRenderer>();
            Art2D.Rect("Mango", transform, new Vector2(-0.05f, 0.35f), new Vector2(0.12f, 0.48f), Art2D.RGB(218, 232, 250), 10);
            Art2D.Disc("Pomo", transform, new Vector2(-0.08f, 0.57f), new Vector2(0.24f, 0.24f), Art2D.RGB(252, 191, 94), 13);
        }

        public void SetOpen(bool opened)
        {
            if (lamp != null) lamp.color = opened ? Art2D.RGB(88, 255, 196) : Art2D.RGB(255, 108, 134);
        }
    }

    public class ReactorController : MonoBehaviour
    {
        private SpriteRenderer[] lights = new SpriteRenderer[4];
        private SpriteRenderer energy;

        public void Build()
        {
            name = "REACTOR - Deposito cooperativo";
            Art2D.Disc("Sombra circular", transform, new Vector2(0, -0.17f), new Vector2(1.8f, 0.35f), Art2D.RGB(5, 10, 24, 210), 9);
            Art2D.Rect("Base", transform, new Vector2(0, 0.17f), new Vector2(1.7f, 1.35f), Art2D.RGB(58, 79, 114), 10);
            Art2D.Rect("Panel base", transform, new Vector2(0, 0.13f), new Vector2(1.47f, 1.08f), Art2D.RGB(21, 38, 65), 11);
            Art2D.Disc("Anillo", transform, new Vector2(0, 0.38f), new Vector2(0.85f, 0.85f), Art2D.RGB(76, 102, 145), 12);
            energy = Art2D.Disc("Centro reactor", transform, new Vector2(0, 0.38f), new Vector2(0.57f, 0.57f), Art2D.RGB(48, 75, 90), 13).GetComponent<SpriteRenderer>();
            for (int i = 0; i < lights.Length; i++)
            {
                float x = -0.52f + i * 0.35f;
                lights[i] = Art2D.Disc("Slot " + i, transform, new Vector2(x, -0.28f),
                    new Vector2(0.22f, 0.22f), Art2D.RGB(55, 71, 91), 14).GetComponent<SpriteRenderer>();
            }
        }

        public void SetCount(int amount)
        {
            for (int i = 0; i < lights.Length; i++)
                if (lights[i] != null)
                    lights[i].color = i < amount ? Art2D.RGB(255, 218, 109) : Art2D.RGB(55, 71, 91);
        }

        private void Update()
        {
            if (energy != null)
            {
                GameDirector director = GameDirector.Instance;
                float progress = director != null ? director.DeliveredCount / 4f : 0f;
                energy.color = Color.Lerp(Art2D.RGB(42, 71, 91), Art2D.RGB(93, 245, 199), progress * (0.83f + Mathf.Sin(Time.time * 3f) * 0.17f));
            }
        }
    }
}
