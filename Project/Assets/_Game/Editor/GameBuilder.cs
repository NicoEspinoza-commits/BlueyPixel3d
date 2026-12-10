// HERRAMIENTA DE EDITOR (no es parte del juego).
// Genera materiales, sonidos, prefabs, escenas y UI del juego 3D.
// Menú: Herramientas > ... (solo se usó una vez para crear el proyecto base).
using System;
using System.IO;
using TMPro;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;
using Object = UnityEngine.Object;

public static class GameBuilder
{
    const string Root = "Assets/_Game";
    const string FontPath = "Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF.asset";

    static Material mGrass, mSand, mWall, mDoor, mBridge, mCoin, mPlayer, mPusher, mBar, mPillar, mPlatform;
    static AudioClip aJump, aCoin, aDoor, aClick, aMusic;
    static GameObject pPlayer, pCoin, pPusher, pSpinBar, pPillar;
    static TMP_FontAsset font;

    // Paso 1: importa los recursos esenciales de TextMeshPro
    [MenuItem("Herramientas/1 Importar TextMeshPro")]
    public static void ImportTMP()
    {
        var info = UnityEditor.PackageManager.PackageInfo.FindForAssetPath("Packages/com.unity.ugui");
        string pkg = Path.Combine(info.resolvedPath, "Package Resources", "TMP Essential Resources.unitypackage");
        AssetDatabase.ImportPackage(pkg, false);
        AssetDatabase.Refresh();
    }

    // Paso 2: construye todo el juego
    [MenuItem("Herramientas/2 Construir juego 3D")]
    public static void BuildAll()
    {
        EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        if (AssetDatabase.IsValidFolder("Assets/Scenes")) AssetDatabase.DeleteAsset("Assets/Scenes");
        font = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(FontPath);
        if (font == null) throw new Exception("Falta TextMeshPro: ejecuta primero el paso 1");

        CreateMaterials();
        CreateAudio();
        CreatePrefabs();
        CreateMainMenu();
        CreateLevel1();
        CreateGameOver();
        SetupProjectSettings();
        AssetDatabase.SaveAssets();
        Debug.Log("Juego 3D construido.");
    }

    // Texturas pixel art: cactus (pilares) y bloques de tierra (barreras y plataforma del escenario 1)
    public static void ApplyTextures()
    {
        Directory.CreateDirectory($"{Root}/Textures");
        Color green = new Color(0.2f, 0.62f, 0.25f), darkGreen = new Color(0.12f, 0.45f, 0.18f);
        Color brown = new Color(0.55f, 0.35f, 0.2f), darkBrown = new Color(0.4f, 0.24f, 0.12f), stone = new Color(0.62f, 0.5f, 0.38f);

        // Cactus: verde con franjas verticales y puntos negros (espinas)
        var cactusTex = MakeTexture("Cactus", (x, y) =>
        {
            if ((x % 8 == 2 || x % 8 == 6) && y % 4 == (x % 8 == 2 ? 1 : 3)) return Color.black;
            return x % 8 == 0 ? darkGreen : green;
        });
        // Tierra: café con manchas oscuras y piedritas claras
        var dirtTex = MakeTexture("Dirt", (x, y) =>
        {
            int n = (x * 7 + y * 13 + x * y) % 17;
            if (n == 0 || n == 5) return darkBrown;
            if (n == 9) return stone;
            return brown;
        });

        var cactus = TexturedMat("Cactus", cactusTex, new Vector2(3, 2));
        var dirt = TexturedMat("DirtBlock", dirtTex, new Vector2(3, 1));

        // Pilares (prefab): material de cactus
        string pillarPath = $"{Root}/Prefabs/Pillar.prefab";
        var pillar = PrefabUtility.LoadPrefabContents(pillarPath);
        pillar.GetComponent<Renderer>().sharedMaterial = cactus;
        PrefabUtility.SaveAsPrefabAsset(pillar, pillarPath);
        PrefabUtility.UnloadPrefabContents(pillar);

        // Bloques interiores del escenario 1: material de tierra
        var scene = EditorSceneManager.OpenScene($"{Root}/Scenes/Level1.unity");
        var zone1 = GameObject.Find("Escenario1").transform;
        foreach (var name in new[] { "Barrera A", "Barrera B", "Plataforma" })
            zone1.Find(name).GetComponent<Renderer>().sharedMaterial = dirt;
        EditorSceneManager.SaveScene(scene);
        Debug.Log("Texturas aplicadas");
    }

    static Texture2D MakeTexture(string name, Func<int, int, Color> pixel)
    {
        var tex = new Texture2D(16, 16);
        for (int y = 0; y < 16; y++)
            for (int x = 0; x < 16; x++)
                tex.SetPixel(x, y, pixel(x, y));
        string path = $"{Root}/Textures/{name}.png";
        File.WriteAllBytes(path, tex.EncodeToPNG());
        AssetDatabase.ImportAsset(path);
        var imp = (TextureImporter)AssetImporter.GetAtPath(path);
        imp.filterMode = FilterMode.Point; // bordes nítidos (pixel art)
        imp.textureCompression = TextureImporterCompression.Uncompressed;
        imp.SaveAndReimport();
        return AssetDatabase.LoadAssetAtPath<Texture2D>(path);
    }

    static Material TexturedMat(string name, Texture2D tex, Vector2 tiling)
    {
        var m = new Material(Shader.Find("Universal Render Pipeline/Lit"));
        m.SetTexture("_BaseMap", tex);
        m.SetTextureScale("_BaseMap", tiling);
        m.SetColor("_BaseColor", Color.white);
        m.SetFloat("_Smoothness", 0.1f);
        string path = $"{Root}/Materials/{name}.mat";
        AssetDatabase.DeleteAsset(path);
        AssetDatabase.CreateAsset(m, path);
        return m;
    }

    // Bloques de tierra con capa de césped arriba (texturas suaves, no pixeladas)
    public static void ApplyGrassDirtBlocks()
    {
        Color dirtA = new Color(0.45f, 0.29f, 0.17f), dirtB = new Color(0.6f, 0.4f, 0.24f);
        Color grassA = new Color(0.22f, 0.55f, 0.2f), grassB = new Color(0.4f, 0.72f, 0.3f);

        var dirtTex = MakeSmoothTexture("DirtSmooth", dirtA, dirtB, 6f, 0.12f);
        var grassTex = MakeSmoothTexture("GrassSmooth", grassA, grassB, 10f, 0.05f);
        var dirt = TexturedMat("DirtBlock", dirtTex, new Vector2(2, 1));
        var grass = TexturedMat("GrassTop", grassTex, new Vector2(2, 1));

        var scene = EditorSceneManager.OpenScene($"{Root}/Scenes/Level1.unity");
        var zone1 = GameObject.Find("Escenario1").transform;
        foreach (var name in new[] { "Barrera A", "Barrera B", "Plataforma" })
        {
            var block = zone1.Find(name);
            block.GetComponent<Renderer>().sharedMaterial = dirt;

            // Capa de césped: cubo delgado encima, un poco más ancho (sin collider propio)
            var old = block.Find("Cesped");
            if (old != null) Object.DestroyImmediate(old.gameObject);
            var top = GameObject.CreatePrimitive(PrimitiveType.Cube);
            top.name = "Cesped";
            Object.DestroyImmediate(top.GetComponent<BoxCollider>());
            top.GetComponent<Renderer>().sharedMaterial = grass;
            top.transform.SetParent(block, false);
            float h = 0.25f / block.localScale.y;            // 25 cm de césped
            top.transform.localScale = new Vector3(1.04f, h, 1.04f);
            top.transform.localPosition = new Vector3(0, 0.5f - h / 2f + 0.01f, 0);
        }
        EditorSceneManager.SaveScene(scene);
        Debug.Log("Bloques con cesped aplicados");
    }

    // Textura 128x128 con ruido Perlin (suave) y filtro bilineal
    static Texture2D MakeSmoothTexture(string name, Color a, Color b, float scale, float spots)
    {
        const int size = 128;
        var tex = new Texture2D(size, size);
        for (int y = 0; y < size; y++)
            for (int x = 0; x < size; x++)
            {
                float u = x / (float)size, v = y / (float)size;
                float n = Mathf.PerlinNoise(u * scale, v * scale) * 0.7f + Mathf.PerlinNoise(u * scale * 4, v * scale * 4) * 0.3f;
                Color c = Color.Lerp(a, b, n);
                if (Mathf.PerlinNoise(u * 40 + 100, v * 40 + 100) < spots + 0.2f) c *= 0.8f; // manchas suaves
                c.a = 1f;
                tex.SetPixel(x, y, c);
            }
        string path = $"{Root}/Textures/{name}.png";
        File.WriteAllBytes(path, tex.EncodeToPNG());
        AssetDatabase.ImportAsset(path);
        var imp = (TextureImporter)AssetImporter.GetAtPath(path);
        imp.filterMode = FilterMode.Bilinear; // suave, no pixelado
        imp.SaveAndReimport();
        return AssetDatabase.LoadAssetAtPath<Texture2D>(path);
    }

    // Cactus con textura suave: verde con costillas verticales y espinas negras redondas
    public static void ApplySmoothCactus()
    {
        const int size = 128;
        Color light = new Color(0.35f, 0.7f, 0.3f), dark = new Color(0.15f, 0.45f, 0.18f);
        var tex = new Texture2D(size, size);
        for (int y = 0; y < size; y++)
            for (int x = 0; x < size; x++)
            {
                float u = x / (float)size, v = y / (float)size;
                float rib = (Mathf.Sin(u * Mathf.PI * 2 * 8) + 1f) / 2f;           // 8 costillas verticales
                float n = Mathf.PerlinNoise(u * 8, v * 8) * 0.25f;
                Color c = Color.Lerp(dark, light, rib * 0.8f + n);
                // Espinas: puntos negros sobre cada costilla
                float cx = (Mathf.Floor(u * 8) + 0.5f) / 8f;
                float cy = (Mathf.Floor(v * 6 + (Mathf.Floor(u * 8) % 2) * 0.5f) + 0.5f - (Mathf.Floor(u * 8) % 2) * 0.5f) / 6f;
                float d = Vector2.Distance(new Vector2(u, v), new Vector2(cx, cy)) * size;
                if (d < 3f) c = Color.Lerp(Color.black, c, Mathf.Clamp01(d - 2f));
                c.a = 1f;
                tex.SetPixel(x, y, c);
            }
        string path = $"{Root}/Textures/CactusSmooth.png";
        File.WriteAllBytes(path, tex.EncodeToPNG());
        AssetDatabase.ImportAsset(path);
        var imp = (TextureImporter)AssetImporter.GetAtPath(path);
        imp.filterMode = FilterMode.Bilinear;
        imp.SaveAndReimport();

        // Se modifica el material existente (los pilares ya lo usan)
        var mat = AssetDatabase.LoadAssetAtPath<Material>($"{Root}/Materials/Cactus.mat");
        mat.SetTexture("_BaseMap", AssetDatabase.LoadAssetAtPath<Texture2D>(path));
        mat.SetTextureScale("_BaseMap", new Vector2(1, 1));
        EditorUtility.SetDirty(mat);
        AssetDatabase.SaveAssets();
        Debug.Log("Cactus suavizado");
    }

    // Agrega DeadlyObstacle a los prefabs existentes sin regenerar el nivel
    public static void AddDeadlyToPrefabs()
    {
        foreach (var name in new[] { "Pillar", "SpinBar" })
        {
            string path = $"{Root}/Prefabs/{name}.prefab";
            var root = PrefabUtility.LoadPrefabContents(path);
            if (root.GetComponent<DeadlyObstacle>() == null) root.AddComponent<DeadlyObstacle>();
            PrefabUtility.SaveAsPrefabAsset(root, path);
            PrefabUtility.UnloadPrefabContents(root);
        }
        Debug.Log("DeadlyObstacle agregado");
    }

    [MenuItem("Herramientas/3 Build Windows")]
    public static void BuildWindows()
    {
        var options = new BuildPlayerOptions
        {
            scenes = new[] { $"{Root}/Scenes/MainMenu.unity", $"{Root}/Scenes/Level1.unity", $"{Root}/Scenes/GameOver.unity" },
            locationPathName = "../Build/BlueyPixel3D.exe",
            target = BuildTarget.StandaloneWindows64,
        };
        var report = BuildPipeline.BuildPlayer(options);
        Debug.Log("Build: " + report.summary.result);
        if (Application.isBatchMode && report.summary.result != UnityEditor.Build.Reporting.BuildResult.Succeeded)
            EditorApplication.Exit(1);
    }

    static void SetupProjectSettings()
    {
        EditorBuildSettings.scenes = new[]
        {
            new EditorBuildSettingsScene($"{Root}/Scenes/MainMenu.unity", true),
            new EditorBuildSettingsScene($"{Root}/Scenes/Level1.unity", true),
            new EditorBuildSettingsScene($"{Root}/Scenes/GameOver.unity", true),
        };
        PlayerSettings.productName = "BlueyPixel 3D";
        PlayerSettings.companyName = "NE Games";
        PlayerSettings.fullScreenMode = FullScreenMode.Windowed;
        PlayerSettings.defaultScreenWidth = 1280;
        PlayerSettings.defaultScreenHeight = 720;
        PlayerSettings.resizableWindow = true;
    }

    // ---------- Materiales (URP/Lit) ----------
    static void CreateMaterials()
    {
        mGrass = Mat("Grass", new Color(0.35f, 0.7f, 0.35f));
        mSand = Mat("Sand", new Color(0.9f, 0.8f, 0.55f));
        mWall = Mat("Wall", new Color(0.55f, 0.55f, 0.65f));
        mDoor = Mat("Door", new Color(0.85f, 0.2f, 0.2f), 0f, 0.6f);
        mBridge = Mat("Bridge", new Color(0.55f, 0.35f, 0.2f));
        mCoin = Mat("Coin", new Color(1f, 0.8f, 0.1f), 0.3f, 0.6f);
        mPlayer = Mat("Player", new Color(0.2f, 0.45f, 0.95f), 0.2f, 0.7f);
        mPusher = Mat("Pusher", new Color(0.9f, 0.45f, 0.1f));
        mBar = Mat("SpinBar", new Color(0.75f, 0.2f, 0.75f));
        mPillar = Mat("Pillar", new Color(0.4f, 0.4f, 0.5f));
        mPlatform = Mat("Platform", new Color(0.3f, 0.6f, 0.85f));
    }

    static Material Mat(string name, Color color, float metallic = 0f, float smoothness = 0.3f)
    {
        var m = new Material(Shader.Find("Universal Render Pipeline/Lit"));
        m.SetColor("_BaseColor", color);
        m.SetFloat("_Metallic", metallic);
        m.SetFloat("_Smoothness", smoothness);
        string path = $"{Root}/Materials/{name}.mat";
        AssetDatabase.DeleteAsset(path);
        AssetDatabase.CreateAsset(m, path);
        return m;
    }

    // ---------- Audio retro generado por código ----------
    static void CreateAudio()
    {
        aJump = MakeWav("Jump", 0.15f, t => Square(Mathf.Lerp(300, 700, t / 0.15f), t) * (1 - t / 0.15f));
        aCoin = MakeWav("Coin", 0.25f, t => Square(t < 0.07f ? 988 : 1319, t) * (1 - t / 0.25f));
        aDoor = MakeWav("Door", 0.5f, t => Square(Mathf.Lerp(120, 60, t / 0.5f), t) * (1 - t / 0.5f));
        aClick = MakeWav("Click", 0.05f, t => Square(800, t) * (1 - t / 0.05f));
        float[] notes = { 523, 659, 784, 659, 587, 698, 880, 698, 523, 659, 784, 1047, 988, 784, 659, 587 };
        float[] bass = { 131, 131, 175, 175, 131, 131, 196, 196 };
        const float noteLen = 0.25f;
        aMusic = MakeWav("Music", notes.Length * noteLen * 2, t =>
        {
            int i = (int)(t / noteLen);
            float melody = Square(notes[i % notes.Length], t) * Mathf.Clamp01(1 - (t % noteLen) / noteLen) * 0.5f;
            float low = Mathf.Sin(2 * Mathf.PI * bass[(i / 2) % bass.Length] * t) * 0.5f;
            return (melody + low) * 0.6f;
        });
    }

    static float Square(float freq, float t) => Mathf.Sin(2 * Mathf.PI * freq * t) >= 0 ? 0.3f : -0.3f;

    static AudioClip MakeWav(string name, float seconds, Func<float, float> sample)
    {
        const int rate = 22050;
        int count = (int)(seconds * rate);
        string path = $"{Root}/Audio/{name}.wav";
        using (var bw = new BinaryWriter(File.Create(path)))
        {
            bw.Write("RIFF".ToCharArray()); bw.Write(36 + count * 2); bw.Write("WAVE".ToCharArray());
            bw.Write("fmt ".ToCharArray()); bw.Write(16); bw.Write((short)1); bw.Write((short)1);
            bw.Write(rate); bw.Write(rate * 2); bw.Write((short)2); bw.Write((short)16);
            bw.Write("data".ToCharArray()); bw.Write(count * 2);
            for (int i = 0; i < count; i++)
                bw.Write((short)(Mathf.Clamp(sample(i / (float)rate), -1f, 1f) * short.MaxValue));
        }
        AssetDatabase.ImportAsset(path);
        return AssetDatabase.LoadAssetAtPath<AudioClip>(path);
    }

    // ---------- Prefabs ----------
    static void CreatePrefabs()
    {
        var bouncy = new PhysicsMaterial("PlayerBall") { bounciness = 0.3f, dynamicFriction = 0.6f, staticFriction = 0.6f };
        AssetDatabase.DeleteAsset($"{Root}/Physics/PlayerBall.physicMaterial");
        AssetDatabase.CreateAsset(bouncy, $"{Root}/Physics/PlayerBall.physicMaterial");

        // Jugador: esfera con física
        var player = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        player.name = "Player";
        player.tag = "Player";
        player.GetComponent<Renderer>().sharedMaterial = mPlayer;
        player.GetComponent<SphereCollider>().sharedMaterial = bouncy;
        var rb = player.AddComponent<Rigidbody>();
        rb.mass = 1f;
        rb.linearDamping = 0.3f;
        rb.angularDamping = 0.5f;
        rb.interpolation = RigidbodyInterpolation.Interpolate;
        rb.collisionDetectionMode = CollisionDetectionMode.Continuous;
        player.AddComponent<AudioSource>().playOnAwake = false;
        Set(player.AddComponent<PlayerController>(), "jumpSound", aJump);
        pPlayer = SavePrefab(player);

        // Moneda: cilindro delgado que gira
        var coin = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        coin.name = "Coin";
        coin.transform.localScale = new Vector3(0.8f, 0.05f, 0.8f);
        coin.transform.rotation = Quaternion.Euler(90f, 0f, 0f);
        coin.GetComponent<Renderer>().sharedMaterial = mCoin;
        Object.DestroyImmediate(coin.GetComponent<CapsuleCollider>());
        var sc = coin.AddComponent<SphereCollider>();
        sc.isTrigger = true; sc.radius = 0.7f;
        Set(coin.AddComponent<Rotator>(), "rotationSpeed", new Vector3(0f, 120f, 0f));
        Set(coin.AddComponent<Coin>(), "pickupSound", aCoin);
        pCoin = SavePrefab(coin);

        // Bloque que se mueve de lado a lado
        var pusher = GameObject.CreatePrimitive(PrimitiveType.Cube);
        pusher.name = "Pusher";
        pusher.transform.localScale = new Vector3(1.5f, 1f, 1.5f);
        pusher.GetComponent<Renderer>().sharedMaterial = mPusher;
        pusher.AddComponent<Rigidbody>().isKinematic = true;
        pusher.AddComponent<MovingObstacle>();
        pPusher = SavePrefab(pusher);

        // Barra giratoria
        var bar = GameObject.CreatePrimitive(PrimitiveType.Cube);
        bar.name = "SpinBar";
        bar.transform.localScale = new Vector3(6f, 0.6f, 0.6f);
        bar.GetComponent<Renderer>().sharedMaterial = mBar;
        bar.AddComponent<Rigidbody>().isKinematic = true;
        Set(bar.AddComponent<Rotator>(), "rotationSpeed", new Vector3(0f, 70f, 0f));
        bar.AddComponent<DeadlyObstacle>(); // mata al tocarla
        pSpinBar = SavePrefab(bar);

        // Pilar (obstáculo fijo)
        var pillar = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        pillar.name = "Pillar";
        pillar.transform.localScale = new Vector3(1.2f, 1.5f, 1.2f);
        pillar.GetComponent<Renderer>().sharedMaterial = mPillar;
        pillar.AddComponent<DeadlyObstacle>(); // mata al tocarlo
        pPillar = SavePrefab(pillar);
    }

    static GameObject SavePrefab(GameObject go)
    {
        var prefab = PrefabUtility.SaveAsPrefabAsset(go, $"{Root}/Prefabs/{go.name}.prefab");
        Object.DestroyImmediate(go);
        return prefab;
    }

    static void Set(Object target, string field, object value)
    {
        var so = new SerializedObject(target);
        var p = so.FindProperty(field) ?? throw new Exception($"Campo '{field}' no existe en {target}");
        switch (value)
        {
            case float f: p.floatValue = f; break;
            case int i: p.intValue = i; break;
            case string s: p.stringValue = s; break;
            case Vector3 v: p.vector3Value = v; break;
            case Object o: p.objectReferenceValue = o; break;
        }
        so.ApplyModifiedPropertiesWithoutUndo();
    }

    // ---------- Escenario ----------
    static GameObject Block(string name, Vector3 pos, Vector3 scale, Material mat, Transform parent)
    {
        var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
        go.name = name;
        go.transform.SetParent(parent);
        go.transform.position = pos;
        go.transform.localScale = scale;
        go.GetComponent<Renderer>().sharedMaterial = mat;
        return go;
    }

    static GameObject Spawn(GameObject prefab, Vector3 pos, Transform parent)
    {
        var go = (GameObject)PrefabUtility.InstantiatePrefab(prefab, parent);
        go.transform.position = pos;
        return go;
    }

    static void CreateLevel1()
    {
        EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);
        // Cielo: skybox procedural azul (también bajo el horizonte, para que el fondo sea cielo)
        var sky = new Material(Shader.Find("Skybox/Procedural"));
        sky.SetColor("_SkyTint", new Color(0.35f, 0.6f, 1f));
        sky.SetColor("_GroundColor", new Color(0.55f, 0.78f, 1f));
        sky.SetFloat("_AtmosphereThickness", 0.7f);
        AssetDatabase.DeleteAsset($"{Root}/Materials/Sky.mat");
        AssetDatabase.CreateAsset(sky, $"{Root}/Materials/Sky.mat");
        RenderSettings.skybox = sky;
        var cam = Camera.main;
        NewMusic();

        // ===== Escenario 1 =====
        var zone1 = new GameObject("Escenario1").transform;
        Block("Suelo", new Vector3(0, -0.5f, 0), new Vector3(20, 1, 20), mGrass, zone1);
        Block("Muro Oeste", new Vector3(-10.5f, 1.5f, 0), new Vector3(1, 3f, 20), mWall, zone1);
        Block("Muro Este", new Vector3(10.5f, 1.5f, 0), new Vector3(1, 3f, 20), mWall, zone1);
        Block("Muro Sur", new Vector3(0, 1.5f, -10.5f), new Vector3(22, 3f, 1), mWall, zone1);
        Block("Muro Norte Izq", new Vector3(-6.5f, 1.5f, 10.5f), new Vector3(9, 3f, 1), mWall, zone1);
        Block("Muro Norte Der", new Vector3(6.5f, 1.5f, 10.5f), new Vector3(9, 3f, 1), mWall, zone1);
        Block("Barrera A", new Vector3(-5.5f, 0.75f, -4), new Vector3(7, 1.5f, 1), mWall, zone1);
        Block("Barrera B", new Vector3(5.5f, 0.75f, 4), new Vector3(7, 1.5f, 1), mWall, zone1);
        Block("Plataforma", new Vector3(-6, 0.75f, 5), new Vector3(3, 1.5f, 3), mPlatform, zone1);
        Spawn(pSpinBar, new Vector3(0, 0.4f, 0), zone1);

        var coins1 = new GameObject("Monedas Escenario1").transform;
        coins1.SetParent(zone1);
        foreach (var p in new[] { new Vector3(-8, 0.8f, -7), new Vector3(8, 0.8f, -7), new Vector3(8, 0.8f, 0),
                                  new Vector3(0, 0.8f, 7), new Vector3(-6, 2.3f, 5) })
            Spawn(pCoin, p, coins1);

        // Puerta que bloquea el paso al escenario 2
        var door = Block("Puerta", new Vector3(0, 1.5f, 10.5f), new Vector3(4, 3, 1), mDoor, null);
        var d = door.AddComponent<Door>();
        Set(d, "coinsRequired", 5);
        Set(d, "openSound", aDoor);

        // ===== Pasarela =====
        var bridge = new GameObject("Pasarela").transform;
        Block("Puente", new Vector3(0, -0.5f, 17), new Vector3(3, 1, 12), mBridge, bridge);
        var pusher1 = Spawn(pPusher, new Vector3(0, 0.5f, 17), bridge);
        Set(pusher1.GetComponent<MovingObstacle>(), "moveOffset", new Vector3(2.5f, 0, 0));
        Set(pusher1.GetComponent<MovingObstacle>(), "speed", 0.35f);

        // ===== Escenario 2 =====
        var zone2 = new GameObject("Escenario2").transform;
        Block("Suelo", new Vector3(0, -0.5f, 33), new Vector3(20, 1, 20), mSand, zone2);
        Block("Muro Oeste", new Vector3(-10.5f, 1.5f, 33), new Vector3(1, 3f, 20), mWall, zone2);
        Block("Muro Este", new Vector3(10.5f, 1.5f, 33), new Vector3(1, 3f, 20), mWall, zone2);
        Block("Muro Norte", new Vector3(0, 1.5f, 43.5f), new Vector3(22, 3f, 1), mWall, zone2);
        Block("Muro Sur Izq", new Vector3(-6.25f, 1.5f, 22.5f), new Vector3(9.5f, 3f, 1), mWall, zone2);
        Block("Muro Sur Der", new Vector3(6.25f, 1.5f, 22.5f), new Vector3(9.5f, 3f, 1), mWall, zone2);
        foreach (var p in new[] { new Vector3(-6, 1.5f, 28), new Vector3(-2, 1.5f, 30), new Vector3(2, 1.5f, 28),
                                  new Vector3(6, 1.5f, 30), new Vector3(-4, 1.5f, 35), new Vector3(0, 1.5f, 34), new Vector3(4, 1.5f, 35) })
            Spawn(pPillar, p, zone2);
        var pusher2 = Spawn(pPusher, new Vector3(0, 0.5f, 39), zone2);
        Set(pusher2.GetComponent<MovingObstacle>(), "moveOffset", new Vector3(7f, 0, 0));
        Set(pusher2.GetComponent<MovingObstacle>(), "speed", 0.25f);

        var coins2 = new GameObject("Monedas Escenario2").transform;
        coins2.SetParent(zone2);
        foreach (var p in new[] { new Vector3(-8, 0.8f, 26), new Vector3(8, 0.8f, 26), new Vector3(0, 0.8f, 31),
                                  new Vector3(-8, 0.8f, 41), new Vector3(8, 0.8f, 41) })
            Spawn(pCoin, p, coins2);

        // Zona de caída
        var kill = new GameObject("KillZone");
        kill.transform.position = new Vector3(0, -10, 20);
        var kb = kill.AddComponent<BoxCollider>();
        kb.isTrigger = true; kb.size = new Vector3(200, 2, 200);
        kill.AddComponent<KillZone>();

        // Jugador y cámara
        var player = Spawn(pPlayer, new Vector3(0, 0.5f, -7), null);
        cam.transform.position = player.transform.position + new Vector3(0, 12, -8);
        cam.transform.rotation = Quaternion.Euler(56, 0, 0);
        Set(cam.gameObject.AddComponent<CameraFollow>(), "target", player.transform);

        // ===== UI =====
        var canvas = NewCanvas();
        var hudBg = NewPanel(canvas, new Color(0, 0, 0, 0.45f), new Vector2(0, 1), new Vector2(30, -30), new Vector2(420, 80));
        var coinText = NewText(hudBg, "Monedas: 0 / 10", 44, new Color(1f, 0.85f, 0.2f), Vector2.zero);
        var timerBg = NewPanel(canvas, new Color(0, 0, 0, 0.45f), new Vector2(1, 1), new Vector2(-30, -30), new Vector2(360, 80));
        var timerText = NewText(timerBg, "Tiempo: 00:00", 44, Color.white, Vector2.zero);

        var winPanel = NewPanel(canvas, new Color(0, 0, 0, 0.75f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(1000, 620));
        var winText = NewText(winPanel, "¡Ganaste!", 70, new Color(1f, 0.85f, 0.2f), new Vector2(0, 110));
        ((RectTransform)winText.transform).sizeDelta = new Vector2(950, 320);

        var menu = NewMenuController();
        UnityEventTools.AddStringPersistentListener(NewButton(winPanel, "Reintentar", new Vector2(-220, -210)).onClick, menu.LoadScene, "Level1");
        UnityEventTools.AddStringPersistentListener(NewButton(winPanel, "Menú", new Vector2(220, -210)).onClick, menu.LoadScene, "MainMenu");

        var timer = new GameObject("GameTimer").AddComponent<GameTimer>();
        Set(timer, "timerText", timerText);

        var gm = new GameObject("GameManager").AddComponent<GameManager>();
        Set(gm, "coinText", coinText);
        Set(gm, "winPanel", winPanel.gameObject);
        Set(gm, "winText", winText);
        Set(gm, "timer", timer);
        Set(gm, "player", player.GetComponent<PlayerController>());

        EditorSceneManager.SaveScene(EditorSceneManager.GetActiveScene(), $"{Root}/Scenes/Level1.unity");
    }

    static void CreateMainMenu()
    {
        EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        NewMenuCamera(new Color(0.15f, 0.3f, 0.6f));
        NewMusic();
        var canvas = NewCanvas();
        NewText(canvas, "BLUEYPIXEL 3D", 120, Color.white, new Vector2(0, 260));
        NewText(canvas, "Recoge todas las monedas. La puerta se abre al completar el primer escenario.", 34, new Color(1f, 0.85f, 0.2f), new Vector2(0, 130));
        NewText(canvas, "Mover: WASD / Flechas    Saltar: Espacio", 34, Color.white, new Vector2(0, 70));
        var menu = NewMenuController();
        UnityEventTools.AddStringPersistentListener(NewButton(canvas, "Jugar", new Vector2(0, -100)).onClick, menu.LoadScene, "Level1");
        UnityEventTools.AddVoidPersistentListener(NewButton(canvas, "Salir", new Vector2(0, -240)).onClick, menu.QuitGame);
        EditorSceneManager.SaveScene(EditorSceneManager.GetActiveScene(), $"{Root}/Scenes/MainMenu.unity");
    }

    static void CreateGameOver()
    {
        EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        NewMenuCamera(new Color(0.15f, 0.12f, 0.25f));
        var canvas = NewCanvas();
        var result = NewText(canvas, "Game Over", 80, Color.white, new Vector2(0, 200));
        ((RectTransform)result.transform).sizeDelta = new Vector2(1400, 360);
        var menu = NewMenuController();
        Set(menu, "resultText", result);
        UnityEventTools.AddStringPersistentListener(NewButton(canvas, "Reintentar", new Vector2(0, -100)).onClick, menu.LoadScene, "Level1");
        UnityEventTools.AddStringPersistentListener(NewButton(canvas, "Menú", new Vector2(0, -240)).onClick, menu.LoadScene, "MainMenu");
        EditorSceneManager.SaveScene(EditorSceneManager.GetActiveScene(), $"{Root}/Scenes/GameOver.unity");
    }

    // ---------- Ayudantes de escena y UI ----------
    static void NewMenuCamera(Color bg)
    {
        var go = new GameObject("Main Camera") { tag = "MainCamera" };
        var cam = go.AddComponent<Camera>();
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = bg;
        go.AddComponent<AudioListener>();
    }

    static void NewMusic()
    {
        var music = new GameObject("Music").AddComponent<AudioSource>();
        music.clip = aMusic; music.loop = true; music.volume = 0.3f; music.playOnAwake = true;
    }

    static Transform NewCanvas()
    {
        var go = new GameObject("Canvas");
        go.AddComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;
        var scaler = go.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        go.AddComponent<GraphicRaycaster>();
        var es = new GameObject("EventSystem");
        es.AddComponent<EventSystem>();
        es.AddComponent<InputSystemUIInputModule>();
        return go.transform;
    }

    static RectTransform NewPanel(Transform parent, Color color, Vector2 anchor, Vector2 pos, Vector2 size)
    {
        var go = new GameObject("Panel", typeof(RectTransform));
        go.transform.SetParent(parent, false);
        var rt = (RectTransform)go.transform;
        rt.anchorMin = rt.anchorMax = rt.pivot = anchor;
        rt.anchoredPosition = pos;
        rt.sizeDelta = size;
        go.AddComponent<Image>().color = color;
        return rt;
    }

    static TextMeshProUGUI NewText(Transform parent, string content, float size, Color color, Vector2 pos)
    {
        var go = new GameObject("Text (TMP)", typeof(RectTransform));
        go.transform.SetParent(parent, false);
        var rt = (RectTransform)go.transform;
        rt.anchoredPosition = pos;
        rt.sizeDelta = parent is RectTransform prt && prt.GetComponent<Canvas>() == null ? prt.sizeDelta : new Vector2(1800, 160);
        var t = go.AddComponent<TextMeshProUGUI>();
        t.font = font;
        t.text = content;
        t.fontSize = size;
        t.color = color;
        t.fontStyle = FontStyles.Bold;
        t.alignment = TextAlignmentOptions.Center;
        return t;
    }

    static Button NewButton(Transform parent, string label, Vector2 pos)
    {
        var go = new GameObject("Button " + label, typeof(RectTransform));
        go.transform.SetParent(parent, false);
        var rt = (RectTransform)go.transform;
        rt.anchoredPosition = pos;
        rt.sizeDelta = new Vector2(380, 100);
        go.AddComponent<Image>().color = new Color(0.95f, 0.55f, 0.15f);
        var button = go.AddComponent<Button>();
        NewText(go.transform, label, 46, Color.white, Vector2.zero);
        return button;
    }

    static MenuController NewMenuController()
    {
        var go = new GameObject("MenuController");
        go.AddComponent<AudioSource>().playOnAwake = false;
        var menu = go.AddComponent<MenuController>();
        Set(menu, "clickSound", aClick);
        return menu;
    }
}
