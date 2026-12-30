namespace UltraEditor.Classes;

using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using TMPro;
using UltraEditor.Classes.IO.SaveObjects;
using UltraEditor.Libraries;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary> Handles loading and accessing the empty scene. </summary>
public static class EmptySceneLoader
{
    static string[] tips = { "Welcome!", "Hi!", "Welcome to <levelname>", "I'm tired.", "Hi! I'm a terminal", "I despise you", "I don't like you", "Entertain me", "Get away", "Disappear", "Get out of my sight", "Entry 17", "I live in despair", ":3", ":c", "You piss me of", "Shut the fuck up", "I hate people who hate people...", "...but I hate you more", "duviz, why server no work" };

    /// <summary> Whether its already loaded. </summary>
    private static bool _loaded = false;

    /// <summary> Forces the editor to open as soon as the scene loads. </summary>
    public static bool forceEditor = false;

    /// <summary> Forces the editor to load a save as soon as the scene loads. </summary>
    public static string forceSave = "";

    /// <summary> Forces the editor to load a data string as soon as the scene loads, only happens if forceSave is "?". </summary>
    public static string forceSaveData = "";

    /// <summary> Forces the editor to set a scene name, only happens if forceSave is "?". </summary>
    public static string forceLevelName = "";

    /// <summary> Forces the editor to set a scene name to SceneHelper </summary>
    public static string forceLevelGUID = "";

    /// <summary> Load the assetbundle containing the scene. </summary>
    public static void Load()
    {
        // istg why does this crash the game when u dont do this
        AssHelper.Ass<GameObject>("FirstRoom");

        // load asset bundle :3 meow rawr
        Stream bundleStream = Assembly.GetExecutingAssembly().GetManifestResourceStream("UltraEditor.Assets.emptyscene.bundle");

        AssetBundleCreateRequest assetRequest = AssetBundle.LoadFromStreamAsync(bundleStream);
        assetRequest.completed += (_) =>
        {
            Plugin.LogInfo("Loaded Empty Scene bundle.");
            _loaded = true;
        };
    }

    /// <summary> Loads the Empty level. </summary>
    public static Coroutine LoadLevel() =>
        Plugin.Instance.StartCoroutine(LoadLevelAsync());

    /// <summary> Asynchronously loads the Empty level. </summary>
    public static IEnumerator LoadLevelAsync()
    {
        Plugin.LogInfo("Loading Empty Scene.");
        SceneHelper.PendingScene = EditorManager.EditorSceneName;
        SceneHelper.Instance.loadingBlocker.SetActive(true);
        if (!forceEditor && forceSave != "") SceneHelper.SetLoadingSubtext("Loading level...");
        else SceneHelper.SetLoadingSubtext("Loading editor...");
        yield return null;

        if (!_loaded)
        {
            Plugin.LogError("Empty Scene Bundle wasn't loaded before trying to enter the scene.");
            Load();

            // wait til its loaded
            while (!_loaded) yield return null;
        }

        if (SceneHelper.CurrentScene.StartsWith(EditorManager.EditorSceneName))
            SceneHelper.LastScene = SceneHelper.CurrentScene;

        SceneHelper.CurrentScene = EditorManager.EditorSceneName;
        if (forceLevelGUID != "" && forceSave == "?" && !forceEditor)
            SceneHelper.CurrentScene = EditorManager.EditorSceneName + "." + forceLevelGUID;

        AsyncOperation sceneload = SceneManager.LoadSceneAsync("Assets/ULTRAEDITOR/Empty Editor Scene.unity");

        // wait til its loaded
        while (!sceneload.isDone) yield return null;

        Plugin.LogInfo("Scene loaded!");
        SceneHelper.SetLoadingSubtext("");
        SceneHelper.Instance.loadingBlocker.SetActive(false);
        SceneHelper.PendingScene = null;

        // duviz why
        yield return LoadEditor();
    }

    public static string pTime = "";
    public static string pKills = "";
    public static string pStyle = "";
    public static bool forceLevelCanOpenEditor = false;
    public static string forceLevelLayer = defaultLayerName;
    public static string forceLevelImage = "null";

    const string defaultLayerName = "CUSTOM LEVEL";
    const string defaultChallenge = "(NO CHALLENGE)";

    /// <summary> Loads the actual editor or level once the player enter the scene. </summary>
    public static IEnumerator LoadEditor()
    {
        if (forceEditor)
        {
            EditorManager.canOpenEditor = false;
            forceLevelCanOpenEditor = false;
            while (!NewMovement.Instance.activated && SceneHelper.PendingScene == null) { yield return null; }
            OpenEditor();
            forceLevelLayer = defaultLayerName;
        }

        else if (forceSave != "")
        {
            EditorManager.canOpenEditor = false;
            EditorManager.Create();
            EditorManager.DeleteScene(true);
            string levelName = forceSave.Replace(".uterus", ""); // FIXME - the uterus should only be removed on the last occurence
            bool flagFromSave = forceSave != "?";

            if (flagFromSave)
            {
                EditorManager.Instance.LoadShit(forceSave);
                forceLevelCanOpenEditor = false;
                forceLevelLayer = defaultLayerName;
            }
            else
            {
                EditorManager.Instance.LoadSceneFile(forceSaveData);
                levelName = forceLevelName;

                int pt = int.Parse(pTime);
                int pk = int.Parse(pKills);
                int ps = int.Parse(pStyle);

                for (int i = 0; i < 4; i++)
                    StatsManager.Instance.timeRanks[3 - i] = (int)(pt * ((i * 0.25f) + 1f));
                for (int i = 0; i < 4; i++)
                    StatsManager.Instance.killRanks[3 - i] = pk - (i * 5);
                for (int i = 0; i < 4; i++)
                    StatsManager.Instance.styleRanks[3 - i] = ps - (i * 1000);

                StockMapInfo.Instance.assets.LargeImage = forceLevelImage;
            }

            var upperLevelName = levelName.ToUpper();

            EditorManager.Instance.CreateUI();

            var secrets = GetSecrets();
            StatsManager.Instance.secretObjects = secrets.ToArray();
            StockMapInfo.Instance.levelName = upperLevelName;
            StockMapInfo.Instance.layerName = StockMapInfo.Instance.layerName.Replace("EMPTY", forceLevelLayer); // empty is in the default layername
            StockMapInfo.Instance.assets.LargeText = upperLevelName;

            LevelInfoObject levelInfo = GameObject.FindObjectOfType<LevelInfoObject>();

            if (levelInfo)
            {
                var flagIsSave = levelInfo.levelName == "%SAVE%";
                StockMapInfo.Instance.tipOfTheDay = new ScriptableObjects.TipOfTheDay() { tip = levelInfo.tipOfTheDay };
                StockMapInfo.Instance.layerName = levelInfo.levelLayer;
                if (!flagIsSave) StockMapInfo.Instance.levelName = levelInfo.levelName;
                GameObject.FindObjectOfType<FinalDoorOpener>(true).startMusic = levelInfo.playMusicOnDoorOpen;
            }
            else
            {
                SetTipOfTheDay(levelName);
            }

            SetShopTipOfTheDay();

            StockMapInfo.Instance.assets.LargeText = StockMapInfo.Instance.levelName.ToUpper();
            LevelNamePopup.Instance.Invoke("Start", 0); // trigger start event to update level name :3
            DiscordController.Instance.FetchSceneActivity(SceneHelper.CurrentScene);
            SteamController.Instance.FetchSceneActivity(SceneHelper.CurrentScene);
        }

        StatsManager.Instance.gameObject.AddComponent<FogFadeController>();
        StatsManager.Instance.gameObject.AddComponent<TimeTracker>();

        MusicManager.Instance.battleTheme.outputAudioMixerGroup = AudioMixerController.Instance.musicGroup;
        MusicManager.Instance.cleanTheme.outputAudioMixerGroup = AudioMixerController.Instance.musicGroup;
        MusicManager.Instance.bossTheme.outputAudioMixerGroup = AudioMixerController.Instance.musicGroup;
        MusicManager.Instance.GetComponent<AudioSource>().outputAudioMixerGroup = AudioMixerController.Instance.musicGroup;

        // TODO this thing is super delicate and could break in any update so have it in mind
        // signs of it would be music not working or straight up the challenge being something weird that's not default
        ChallengeManager.Instance.challengePanel.transform.parent.Find("ChallengeText").GetComponent<TMP_Text>().text = defaultChallenge;
    }


    public static List<GameObject> GetSecrets()
    {
        List<GameObject> secrets = [];
        int bonusIndex = 0;
        foreach (Bonus secret in UnityObject.FindObjectsOfType<Bonus>(true))
        {
            secret.secretNumber = bonusIndex;
            secrets.Add(secret.gameObject);
            bonusIndex++;
        }

        return secrets;
    }


    public static void SetTipOfTheDay(string levelName)
    {
        StockMapInfo.Instance.tipOfTheDay = new ScriptableObjects.TipOfTheDay()
        {
            tip = tips[UnityEngine.Random.Range(0, tips.Length)].Replace("<levelname>", levelName)
        };
    }

    public static void SetShopTipOfTheDay()
    {
        ShopZone[] shopZone = UnityObject.FindObjectsOfType<ShopZone>(true);
        foreach (var s in shopZone)
        {
            s.tipOfTheDay?.text = StockMapInfo.Instance.tipOfTheDay.tip;
        }
    }

    /// <summary> Tries to open the editor. </summary>
    public static void OpenEditor()
    {
        if (SceneHelper.PendingScene != null) return;

        EditorManager.canOpenEditor = true;
        EditorManager.Create();
    }
}
