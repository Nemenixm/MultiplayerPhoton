using UnityEngine;

namespace ReactorDuo
{
    public class EnergyCell : MonoBehaviour
    {
        public int CellIndex { get; private set; }
        public int State { get; private set; }
        public Vector2 HomePosition { get; private set; }
        private Transform spin;
        private PlayerCharacter carrier;
        private SpriteRenderer center;

        public void Initialize(int id, Vector2 start)
        {
            CellIndex = id;
            HomePosition = start;
            name = "Bateria " + (id + 1);
            Art2D.Disc("Resplandor", transform, Vector2.zero, new Vector2(0.9f, 0.9f), Art2D.RGB(246, 190, 60, 40), 10);
            spin = new GameObject("Cristal giratorio").transform;
            spin.SetParent(transform, false);
            Art2D.Rhombus("Contorno", spin, Vector2.zero, new Vector2(0.51f, 0.65f), Art2D.RGB(110, 69, 30), 19);
            center = Art2D.Rhombus("Nucleo", spin, Vector2.zero, new Vector2(0.40f, 0.54f), Art2D.RGB(255, 222, 105), 20).GetComponent<SpriteRenderer>();
            Art2D.Rhombus("Destello", spin, new Vector2(-0.07f, 0.12f), new Vector2(0.11f, 0.20f), Art2D.RGB(255, 253, 225), 21);
            ApplyState(0, null);
        }

        public void ApplyState(int newState, PlayerCharacter associatedPlayer)
        {
            State = Mathf.Clamp(newState, 0, 3);
            carrier = associatedPlayer;
            gameObject.SetActive(State != 3);
            if (State == 0) transform.position = HomePosition;
        }

        private void Update()
        {
            if (State == 3) return;
            if (State == 1 || State == 2)
            {
                if (carrier != null)
                    transform.position = (Vector2)carrier.transform.position + new Vector2(0, 1.12f + Mathf.Sin(Time.time * 5) * 0.07f);
            }
            else
            {
                transform.position = HomePosition + new Vector2(0, Mathf.Sin(Time.time * 2.2f + CellIndex) * 0.13f);
            }
            if (spin != null)
                spin.localRotation = Quaternion.Euler(0, 0, Mathf.Sin(Time.time * 1.9f + CellIndex) * 15f);
            if (center != null)
                center.color = Color.Lerp(Art2D.RGB(255, 197, 62), Art2D.RGB(255, 239, 153), (Mathf.Sin(Time.time * 4f) + 1f) * 0.5f);
        }
    }
}
