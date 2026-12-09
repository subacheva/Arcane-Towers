#if UNITY_EDITOR
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class ArcaneSceneBuilder
{
    [MenuItem("Arcane Towers/Create Full Playable Arena")]
    public static void CreateArena()
    {
        bool ok = EditorUtility.DisplayDialog("Arcane Towers",
            "Create a NEW scene BattleArena_Auto? Your existing scene will NOT be overwritten. Save your work before continuing.",
            "Create", "Cancel");
        if (!ok) return;
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;

        Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        GameObject cameraObject = new GameObject("Main Camera");
        cameraObject.tag = "MainCamera";
        Camera camera = cameraObject.AddComponent<Camera>();
        camera.orthographic = true;
        camera.orthographicSize = 18.5f;
        camera.clearFlags = CameraClearFlags.Skybox;
        camera.transform.position = new Vector3(0, 25, -18);
        camera.transform.rotation = Quaternion.Euler(55, 0, 0);
        cameraObject.AddComponent<AudioListener>();

        GameObject sun = new GameObject("Directional Light");
        Light light = sun.AddComponent<Light>();
        light.type = LightType.Directional;
        light.intensity = 1.35f;
        sun.transform.rotation = Quaternion.Euler(48, -28, 0);
        RenderSettings.ambientLight = new Color(.63f, .67f, .76f);

        CreateBlock("ArenaGround", new Vector3(0, -.3f, 0), new Vector3(18, .6f, 30), "#488F58");
        CreateBlock("LeftLane", new Vector3(-5, .04f, 0), new Vector3(3.25f, .08f, 28), "#A68A64");
        CreateBlock("RightLane", new Vector3(5, .04f, 0), new Vector3(3.25f, .08f, 28), "#A68A64");
        CreateBlock("River", new Vector3(0, .11f, 0), new Vector3(18, .14f, 2.8f), "#269BC7");
        CreateBlock("LeftBridge", new Vector3(-5, .24f, 0), new Vector3(3.7f, .22f, 3.05f), "#D2B48C");
        CreateBlock("RightBridge", new Vector3(5, .24f, 0), new Vector3(3.7f, .22f, 3.05f), "#D2B48C");
        for (int i = 0; i < 2; i++)
        {
            float x = i == 0 ? -5f : 5f;
            for (int j = 0; j < 2; j++)
            {
                float side = j == 0 ? -1f : 1f;
                CreateBlock("BridgeRail", new Vector3(x - 1.72f, .55f, 0), new Vector3(.14f, .42f, 3f), "#7C5C41");
                CreateBlock("BridgeRail", new Vector3(x + 1.72f, .55f, 0), new Vector3(.14f, .42f, 3f), "#7C5C41");
            }
        }

        ArcaneTower[] player = new ArcaneTower[3];
        ArcaneTower[] enemy = new ArcaneTower[3];
        for (int team = 0; team < 2; team++)
        {
            ArcaneTeam owner = team == 0 ? ArcaneTeam.Player : ArcaneTeam.Enemy;
            ArcaneTower[] array = team == 0 ? player : enemy;
            float sign = team == 0 ? -1f : 1f;
            array[0] = CreateTower(owner, false, 0, new Vector3(-5, 0, sign * 9f));
            array[1] = CreateTower(owner, false, 1, new Vector3(5, 0, sign * 9f));
            array[2] = CreateTower(owner, true, 2, new Vector3(0, 0, sign * 12f));
        }

        GameObject manager = new GameObject("ArcaneGameManager");
        ArcaneGame game = manager.AddComponent<ArcaneGame>();
        game.playerTowers = player;
        game.enemyTowers = enemy;
        game.arenaCamera = camera;
        new GameObject("ArcaneAudio").AddComponent<ArcaneSound>();

        string directory = "Assets/ArcaneTowers/Scenes";
        Directory.CreateDirectory(directory);
        string path = directory + "/BattleArena_Auto.unity";
        EditorSceneManager.SaveScene(scene, path);
        EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(path, true) };
        Selection.activeObject = manager;
        EditorGUIUtility.PingObject(manager);
        Debug.Log("Arcane Towers: created " + path + ". Press Play to test.");
        EditorUtility.DisplayDialog("Arcane Towers", "Scene created: " + path + "\nPress Play and choose one of four cards at the bottom.", "OK");
    }

    private static ArcaneTower CreateTower(ArcaneTeam team, bool fortress, int lane, Vector3 position)
    {
        string prefix = team == ArcaneTeam.Player ? "Player" : "Enemy";
        string name = prefix + (fortress ? "Fortress" : lane == 0 ? "LeftTower" : "RightTower");
        GameObject root = new GameObject(name);
        root.transform.position = position;
        float factor = fortress ? 1.35f : 1f;
        Color main = ReadColor(team == ArcaneTeam.Player ? "#6578B7" : "#B75E5E");
        Color trim = ReadColor(team == ArcaneTeam.Player ? "#9FD8F1" : "#E4A089");
        GameObject pillar = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        pillar.name = "TowerBody"; pillar.transform.SetParent(root.transform, false);
        pillar.transform.localPosition = Vector3.up * (1f * factor);
        pillar.transform.localScale = new Vector3(1.65f * factor, 1f * factor, 1.65f * factor);
        pillar.GetComponent<Renderer>().sharedMaterial = ArcaneFx.Material(main);
        GameObject top = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        top.name = "TowerTop"; top.transform.SetParent(root.transform, false);
        top.transform.localPosition = Vector3.up * (2.05f * factor);
        top.transform.localScale = new Vector3(1.95f * factor, .2f * factor, 1.95f * factor);
        top.GetComponent<Renderer>().sharedMaterial = ArcaneFx.Material(trim);
        GameObject crystal = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        crystal.name = "Crystal"; crystal.transform.SetParent(root.transform, false);
        crystal.transform.localPosition = Vector3.up * (2.48f * factor);
        crystal.transform.localScale = Vector3.one * (.65f * factor);
        crystal.GetComponent<Renderer>().sharedMaterial = ArcaneFx.Material(team == ArcaneTeam.Player ? Color.cyan : new Color(1f, .3f, .1f));
        ArcaneTower component = root.AddComponent<ArcaneTower>();
        component.Setup(team, fortress, lane);
        return component;
    }

    private static GameObject CreateBlock(string name, Vector3 position, Vector3 scale, string hex)
    {
        GameObject go = GameObject.CreatePrimitive(PrimitiveType.Cube);
        go.name = name;
        go.transform.position = position;
        go.transform.localScale = scale;
        go.GetComponent<Renderer>().sharedMaterial = ArcaneFx.Material(ReadColor(hex));
        return go;
    }

    private static Color ReadColor(string hex)
    {
        ColorUtility.TryParseHtmlString(hex, out Color c);
        return c;
    }
}
#endif
