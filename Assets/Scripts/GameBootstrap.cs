using System;
using UnityEngine;

namespace ReactorDuo
{

    public class GameBootstrap : MonoBehaviour
    {
        [Header("True = two people on one keyboard. Uncheck when integrating Photon.")]
        public bool demoLocal = true;
        public static event Action<GameDirector> WorldReady;

        private Transform world;
        private GameDirector director;

        private void Start()
        {
            SetupCamera();
            world = new GameObject("MUNDO | Reactores, plataformas y decoracion").transform;
            BuildBackdrop();
            BuildGeometry();
            EnergyCell[] allCells = BuildCells();
            GateController barrier = BuildGate();
            SwitchController lever = BuildLever();
            ReactorController reactor = BuildReactor();
            GameObject directorObject = new GameObject("GAME DIRECTOR | Sincronizar con Photon");
            director = directorObject.AddComponent<GameDirector>();
            director.Initialize(allCells, barrier, lever, reactor);
            director.ConfigureNetworkMode(!demoLocal, demoLocal);
            GameAudio.Create(transform);

            if (demoLocal)
            {
                SpawnDemoPlayer(1, new Vector2(-7.3f, -3.18f));
                SpawnDemoPlayer(2, new Vector2(7.4f, -3.18f));
            }

            GameObject hud = new GameObject("HUD | Instrucciones y marcador");
            hud.AddComponent<GameHUD>();
            if (WorldReady != null) WorldReady(director);
        }

        private void SetupCamera()
        {
            Camera cam = Camera.main;
            if (cam == null)
            {
                GameObject cameraObject = new GameObject("Main Camera");
                cameraObject.tag = "MainCamera";
                cam = cameraObject.AddComponent<Camera>();
                cameraObject.AddComponent<AudioListener>();
            }
            cam.orthographic = true;
            cam.orthographicSize = 5.45f;
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = Art2D.RGB(10, 17, 36);
            cam.transform.position = new Vector3(0, 0.20f, -10);
        }

        private void BuildBackdrop()
        {
            Art2D.Rect("Fondo azul oscuro", world, new Vector2(0, 0.2f),
                new Vector2(25, 15), Art2D.RGB(11, 19, 39), -80);
            Art2D.Disc("Luna lejana", world, new Vector2(6.8f, 3.22f),
                new Vector2(3.9f, 3.9f), Art2D.RGB(23, 48, 79, 110), -70);
            Art2D.Disc("Halo luna", world, new Vector2(6.8f, 3.22f),
                new Vector2(2.45f, 2.45f), Art2D.RGB(35, 67, 95, 120), -69);
            Art2D.Disc("Luna", world, new Vector2(6.8f, 3.22f),
                new Vector2(1.47f, 1.47f), Art2D.RGB(67, 102, 130, 210), -68);

            System.Random rand = new System.Random(1013);
            for (int i = 0; i < 85; i++)
            {
                float x = Mathf.Lerp(-9.8f, 9.8f, (float)rand.NextDouble());
                float y = Mathf.Lerp(-2.3f, 5.2f, (float)rand.NextDouble());
                float size = rand.NextDouble() < 0.15 ? 0.065f : 0.027f;
                Art2D.Disc("Punto luz fondo " + i, world, new Vector2(x, y),
                    new Vector2(size, size), Art2D.RGB(130, 194, 222, (byte)rand.Next(50, 145)), -61);
            }
            for (int i = 0; i < 23; i++)
            {
                float x = -9.4f + i * 0.92f;
                float height = 1.2f + Mathf.Sin(i * 2.3f) * 0.8f + (i % 3) * 0.22f;
                Art2D.Rect("Silueta industrial " + i, world,
                    new Vector2(x, -3.65f + height / 2), new Vector2(0.72f, height), Art2D.RGB(19, 34, 59), -47);
                if (i % 3 == 0)
                    Art2D.Rect("Ventanas " + i, world,
                        new Vector2(x, -3.65f + height * 0.66f), new Vector2(0.32f, 0.055f), Art2D.RGB(46, 96, 125, 95), -46);
            }
            Art2D.Rect("Linea horizonte", world, new Vector2(0, -3.52f),
                new Vector2(20f, 0.05f), Art2D.RGB(50, 115, 149, 90), -30);
            Art2D.Caption("R E A C T O R    D U O", world, new Vector2(-5.6f, 3.9f),
                1.42f, Art2D.RGB(117, 220, 222, 125), -35);
        }

        private void BuildGeometry()
        {
            CreatePlatform("Suelo principal", new Vector2(0, -4.03f), new Vector2(20f, 0.50f), Art2D.RGB(47, 67, 99));
            Art2D.Rect("Reborde suelo", world, new Vector2(0, -3.79f),
                new Vector2(20f, 0.09f), Art2D.RGB(72, 146, 175), 5);
            for (int i = 0; i < 32; i++)
                Art2D.Rect("Modulo suelo " + i, world,
                    new Vector2(-9.65f + i * 0.62f, -4.10f), new Vector2(0.047f, 0.25f), Art2D.RGB(27, 48, 76), 3);

            CreatePlatform("Plataforma izquierda", new Vector2(-3.67f, -1.97f),
                new Vector2(2.4f, 0.32f), Art2D.RGB(70, 90, 126));
            CreatePlatform("Plataforma derecha", new Vector2(6.32f, -1.97f),
                new Vector2(2.4f, 0.32f), Art2D.RGB(70, 90, 126));
            Art2D.Rect("Luz plataforma izquierda", world, new Vector2(-3.67f, -1.79f),
                new Vector2(2.35f, 0.065f), Art2D.RGB(75, 225, 215), 5);
            Art2D.Rect("Luz plataforma derecha", world, new Vector2(6.32f, -1.79f),
                new Vector2(2.35f, 0.065f), Art2D.RGB(255, 145, 148), 5);

            CreateWall(-9.68f);
            CreateWall(9.68f);
            Art2D.Caption("ZONA A", world, new Vector2(-4.85f, 2.3f), 1.0f, Art2D.RGB(66, 146, 165, 140), -22);
            Art2D.Caption("ZONA B", world, new Vector2(4.75f, 2.3f), 1.0f, Art2D.RGB(163, 90, 123, 140), -22);
        }

        private void CreatePlatform(string title, Vector2 position, Vector2 dimensions, Color color)
        {
            GameObject platform = Art2D.Rect(title, world, position, dimensions, color, 2);
            BoxCollider2D col = platform.AddComponent<BoxCollider2D>();
            col.size = Vector2.one;
            platform.AddComponent<PlatformSurface>();
        }

        private void CreateWall(float x)
        {
            GameObject wall = Art2D.Rect("Limite del mapa", world, new Vector2(x, -0.2f),
                new Vector2(0.3f, 7.8f), Art2D.RGB(42, 67, 101), 2);
            wall.AddComponent<BoxCollider2D>();
        }

        private EnergyCell[] BuildCells()
        {
            Vector2[] locations = {
                new Vector2(-8.42f, -2.94f), new Vector2(-3.67f, -0.95f),
                new Vector2(3.1f, -2.94f), new Vector2(6.32f, -0.95f)
            };
            EnergyCell[] result = new EnergyCell[locations.Length];
            for (int i = 0; i < locations.Length; i++)
            {
                GameObject item = new GameObject("Bateria");
                item.transform.SetParent(world, false);
                result[i] = item.AddComponent<EnergyCell>();
                result[i].Initialize(i, locations[i]);
            }
            return result;
        }

        private GateController BuildGate()
        {
            GameObject go = new GameObject("Compuerta central");
            go.transform.SetParent(world, false);
            go.transform.position = new Vector2(0.35f, -0.04f);
            GateController gate = go.AddComponent<GateController>();
            gate.Build();
            return gate;
        }

        private SwitchController BuildLever()
        {
            GameObject go = new GameObject("Control de la compuerta");
            go.transform.SetParent(world, false);
            go.transform.position = new Vector2(-1.2f, -3.02f);
            SwitchController lever = go.AddComponent<SwitchController>();
            lever.Build();
            Art2D.Caption("PALANCA  [F / SHIFT]", world, new Vector2(-1.15f, -1.97f),
                0.65f, Art2D.RGB(162, 224, 227), 25);
            return lever;
        }

        private ReactorController BuildReactor()
        {
            GameObject go = new GameObject("Deposito de baterias");
            go.transform.SetParent(world, false);
            go.transform.position = new Vector2(-6.15f, -3.05f);
            ReactorController reactor = go.AddComponent<ReactorController>();
            reactor.Build();
            Art2D.Caption("REACTOR   0 / 4", world, new Vector2(-6.15f, -1.68f),
                0.75f, Art2D.RGB(235, 220, 154), 25);
            return reactor;
        }

        private void SpawnDemoPlayer(int index, Vector2 location)
        {
            GameObject prefab = Resources.Load<GameObject>("Player");
            GameObject go = prefab != null ? Instantiate(prefab, location, Quaternion.identity)
                                          : new GameObject("Robot " + index);
            if (go.GetComponent<Rigidbody2D>() == null) go.AddComponent<Rigidbody2D>();
            if (go.GetComponent<BoxCollider2D>() == null) go.AddComponent<BoxCollider2D>();
            PlayerCharacter player = go.GetComponent<PlayerCharacter>();
            if (player == null) player = go.AddComponent<PlayerCharacter>();
            player.Configure(index, true, location);
            director.RegisterPlayer(index, player);
        }
    }
}
