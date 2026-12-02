using UnityEngine;

namespace ReactorDuo
{
    public static class Art2D
    {
        private static Sprite square;
        private static Sprite circle;
        private static Sprite diamond;

        private static Sprite MakeSprite(int size, System.Func<float, float, bool> predicate)
        {
            Texture2D texture = new Texture2D(size, size, TextureFormat.RGBA32, false);
            texture.filterMode = FilterMode.Bilinear;
            texture.wrapMode = TextureWrapMode.Clamp;
            Color[] colors = new Color[size * size];
            for (int y = 0; y < size; y++)
                for (int x = 0; x < size; x++)
                {
                    float u = ((x + 0.5f) / size) * 2f - 1f;
                    float v = ((y + 0.5f) / size) * 2f - 1f;
                    colors[y * size + x] = predicate(u, v) ? Color.white : Color.clear;
                }
            texture.SetPixels(colors);
            texture.Apply(false, true);
            texture.hideFlags = HideFlags.DontSave;
            Sprite sprite = Sprite.Create(texture, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), size);
            sprite.hideFlags = HideFlags.DontSave;
            return sprite;
        }

        public static Sprite Square { get { return square != null ? square : (square = MakeSprite(16, (x, y) => true)); } }
        public static Sprite Circle { get { return circle != null ? circle : (circle = MakeSprite(64, (x, y) => x * x + y * y < 0.94f)); } }
        public static Sprite Diamond { get { return diamond != null ? diamond : (diamond = MakeSprite(64, (x, y) => Mathf.Abs(x) + Mathf.Abs(y) < 0.95f)); } }

        public static Color RGB(byte r, byte g, byte b, byte a = 255)
        {
            return new Color32(r, g, b, a);
        }

        public static GameObject Rect(string name, Transform parent, Vector2 position, Vector2 size, Color color, int layer = 0)
        {
            return Graphic(name, parent, position, size, color, Square, layer);
        }

        public static GameObject Disc(string name, Transform parent, Vector2 position, Vector2 size, Color color, int layer = 0)
        {
            return Graphic(name, parent, position, size, color, Circle, layer);
        }

        public static GameObject Rhombus(string name, Transform parent, Vector2 position, Vector2 size, Color color, int layer = 0)
        {
            return Graphic(name, parent, position, size, color, Diamond, layer);
        }

        private static GameObject Graphic(string name, Transform parent, Vector2 position, Vector2 size, Color color, Sprite sprite, int layer)
        {
            GameObject go = new GameObject(name);
            if (parent != null) go.transform.SetParent(parent, false);
            go.transform.localPosition = new Vector3(position.x, position.y, 0);
            go.transform.localScale = new Vector3(size.x, size.y, 1);
            SpriteRenderer renderer = go.AddComponent<SpriteRenderer>();
            renderer.sprite = sprite;
            renderer.color = color;
            renderer.sortingOrder = layer;
            return go;
        }

        public static TextMesh Caption(string text, Transform parent, Vector2 position, float size, Color color, int layer = 0)
        {
            GameObject go = new GameObject("Texto - " + text);
            if (parent != null) go.transform.SetParent(parent, false);
            go.transform.localPosition = position;
            TextMesh mesh = go.AddComponent<TextMesh>();
            mesh.text = text;
            mesh.fontSize = 64;
            mesh.characterSize = size / 64f;
            mesh.anchor = TextAnchor.MiddleCenter;
            mesh.alignment = TextAlignment.Center;
            mesh.color = color;
            MeshRenderer renderer = go.GetComponent<MeshRenderer>();
            if (renderer != null) renderer.sortingOrder = layer;
            return mesh;
        }
    }
}
