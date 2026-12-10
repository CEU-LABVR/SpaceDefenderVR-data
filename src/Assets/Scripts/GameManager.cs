using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using Unity.VisualScripting;
using Unity.XR.CoreUtils;
using UnityEngine;
using UnityEngine.InputSystem.HID;
using UnityEngine.SocialPlatforms.Impl;
using UnityEngine.UI;
using UnityEngine.UIElements;
using Image = UnityEngine.UI.Image;
using Random = UnityEngine.Random;
using Unity.Logging;
using Unity.Logging.Sinks;
using System.IO;
using static Unity.Burst.Intrinsics.X86;
using static UnityEngine.GraphicsBuffer;

public class GameManager : MonoBehaviour
{
    public readonly string GAME_VERSION = "1.0.1/2024.10.14";
    public static GameManager Instance { get; private set; }
    public GameObject[] MeteoritesPrefabs;
    public GameObject Explosion;
    public GameObject LaserGO;
    private LineRenderer LaserLR;
    public Camera Camera;
    public Image cross;
    public TMP_Text EndPanel_TMP;
    private GameObject EndPanel;

    public GameSettings GS;

    public int ScoreTotal { get; private set; }
    public int ScoreLast { get; private set; }
    public int CountSuccess { get; private set; }
    public int CountFailed { get; private set; }
    public int LevelCurrent { get; private set; }

    public enum GameState { Initial, Setup, Running, Ending, SavingGame, Ended };
    public GameState CurrentGameState;

    private List<float> ScoreTrackList = new List<float>();
    private RandomMeteoriteData[] rmdArray;
    private int RandomDataIndex;

    public class RandomMeteoriteData
    {
        public Vector3 SpawnPosition;
        public float ChanceToCross;
        public int Type;
    }

    public bool isTargeting { get; private set; }
    public Meteorite currentTarget { get; private set; }
    private int timeCurrent = 0;
    private float timeStartingProgram;
    private static readonly Vector3 LaserTopPosition = new Vector3(0, 6, -5);
    private static readonly Vector3 LaserBottomPosition = new Vector3(0, -4, -5);
    private static readonly string[] TEXT_INSTRUCTIONS = {
        "<size=300%>¡Hola!</size>",
        "Como puedes ver, estás en una estación espacial y estás aquí con una importante tarea.",
        "Varios peligros como meteoritos y basura espacial acechan la Tierra y tienes que ayudarnos a destruirlos.",
        "Para conseguirlo tienes que girar la cabeza hasta localizar el elemento y apuntarlo con la mirilla.",
        "Si lo estás haciendo correctamente, verás que la mirilla se pone en verde y la barra inferior empezará a llenarse.",
        "Tienes que seguir el elemento hasta que la barra se llene y entonces aparecerá un rayo que lo destruirá.",
        "Después de destruirlo aparecerá otro peligro y tendrás que repetir el proceso.",
        "Tienes cuatro minutos para hacerlo lo mejor posible, pero ten cuidado, cada vez será más complicado.",
        "<size=200%>¡Mucha suerte!</size>",
    };
    private static readonly float[] TEXT_INSTRUCTIONS_DELAY =
    {
        0, 1, 6.7f, 13.15f, 18.75f, 25.09f, 31.08f, 36.09f, 41.83f, 44.5f
    };
    private const int TEXT_INSTRUCTIONS_COUNTDOWN = 3;
    private bool PLAY_INTRO = true;

    private void Awake()
    {
        // If there is an instance, and it's not me, delete myself.
        if (Instance != null && Instance != this)
        {
            Destroy(this);
        }
        else
        {
            Instance = this;
            #if (UNITY_EDITOR)
                PLAY_INTRO = false;
            #endif

            DateTime dt = DateTime.Now;
            string path = Path.Combine(Application.persistentDataPath, dt.Year + dt.Month.ToString("00") + dt.Day.ToString("00") + "_"
                + dt.Hour.ToString("00") + dt.Minute.ToString("00") + dt.Second.ToString("00") + ".log");
            Log.Logger = new Unity.Logging.Logger(new LoggerConfig()
                .MinimumLevel.Debug()
                .WriteTo.JsonFile(path, minLevel: LogLevel.Verbose)
                .WriteTo.UnityEditorConsole(outputTemplate: "{Timestamp} || {Level} || {Message}", minLevel: LogLevel.Info));
            Log.Info("Logger file can be found at " + path);

            EndPanel = EndPanel_TMP.transform.parent.parent.gameObject;
            LaserLR = LaserGO.GetComponent<LineRenderer>();
            EndPanel.SetActive(false);
            CurrentGameState = GameState.Initial;
        }
    }

    private void Start()
    {
        Log.Info(JsonUtility.ToJson(GS));
        ScoreTotal = 0;
        LevelCurrent = 1;
        CountSuccess = 0;
        CountFailed = 0;
        RandomDataIndex = 0;
        isTargeting = false;

        if (GS.RANDOM_SEED != 0)
        {
            Random.InitState(GS.RANDOM_SEED);
            rmdArray = new RandomMeteoriteData[100];
            for (int i = 0; i < 100; i++)
            {

                rmdArray[i] = GetRandomMeteoriteData();
            }
        }
        else
        {
            rmdArray = new RandomMeteoriteData[0];
        }
        StartCoroutine(CountDownToStart());
    }

    private void SpawnInitialMeteorites()
    {
        for (int i = 0; i < GS.INITIAL_NUMBER_METEORITES; i++)
        {
            SpawnMeteorite();
        }
        timeStartingProgram = Time.realtimeSinceStartup;
        Log.Info("Game setup ready at: " + timeStartingProgram);
    }

    void Update()
    {
        if (Input.GetKey(KeyCode.F12))
        {
            Application.Quit();
        }
        if (CurrentGameState == GameState.Running || CurrentGameState == GameState.Ending)
        {
            int time = (int)(Time.realtimeSinceStartup - timeStartingProgram);
            // Layer 6 es la de los meteoritos
            int layerMask = 1 << 6;

            RaycastHit hit;
            Ray ray = Camera.ScreenPointToRay(new Vector3(Camera.pixelWidth / 2, Camera.pixelHeight / 2)); // El punto central de la cámara
            if (Physics.Raycast(ray, out hit, Mathf.Infinity, layerMask))
            {
                Meteorite tmpTarget = hit.collider.GetComponent<Meteorite>();
                if (!isTargeting)
                {
                    isTargeting = true;
                    currentTarget = tmpTarget;
                    currentTarget.StartTargeting();
                    cross.color = new Color32(0, 255, 0, 255); // Verde
                }
                else if (currentTarget != tmpTarget)
                {
                    currentTarget.StopTargeting();
                    currentTarget = tmpTarget;
                    currentTarget.StartTargeting();
                }
            }
            else
            {
                if (isTargeting)
                {
                    isTargeting = false;
                    cross.color = new Color32(255, 255, 255, 255); // Blanco
                    currentTarget.StopTargeting();
                    HUDManager.Instance.ResetSlider();
                }
            }
            if (time > timeCurrent)
            {
                timeCurrent = time;
                HUDManager.Instance.SetTime(time);
            }
            if (CurrentGameState == GameState.Running && time >= GS.GAME_DURATION)
            {
                CurrentGameState = GameState.Ending;
            }
        }
    }
    private void SpawnMeteorite()
    {
        RandomMeteoriteData rmd;
        if (RandomDataIndex < rmdArray.Length)
        {
            rmd = rmdArray[RandomDataIndex++];
        }
        else
        {
            rmd = GetRandomMeteoriteData();
        }
        bool isCrossing = rmd.ChanceToCross < Mathf.Min(GS.CROSSING_FACTOR_START + GS.CROSSING_FACTOR_INCREASE * (LevelCurrent - 1), GS.CROSSING_FACTOR_MAX);
        float distanceFactor = MathF.Pow(GS.DISTANCE_FACTOR, LevelCurrent - 1);
        float distance = GS.DISTANCE_DEFAULT * distanceFactor;
        Vector3 position = distance * rmd.SpawnPosition;
        int type = rmd.Type;
        float speedFactor = MathF.Pow(GS.SPEED_FACTOR, LevelCurrent - 1);
        float speed = GS.SPEED_DEFAULT * speedFactor;
        float scaleModifier = GS.SCALE_DEFAULT * MathF.Pow(GS.SCALE_FACTOR, LevelCurrent - 1);
        GameObject meteoriteGO = Instantiate(MeteoritesPrefabs[type], position, Quaternion.identity);
        Meteorite meteorite = meteoriteGO.GetComponent<Meteorite>();
        Vector3 target = Vector3.zero;
        if (isCrossing)
        {
            target.x = position.x - Mathf.Sign(position.x) * distance;
            target.y = position.y - Mathf.Sign(position.y) * distance;
        }
        meteorite.Configure(GS, target, speed, speedFactor, scaleModifier, distanceFactor, isCrossing, GS.TIME_TARGETING, LevelCurrent);
    }

    /*
     * Genera un Vector3 aleatorio posicionado en un arco en frente del jugador a una distancia determinada
     */
    private Vector3 GetMeteoriteSpawnPoint(float radius)
    {
        float polarAngle = Random.Range(-GS.ANGLE_CERVICAL_EXTENSION, GS.ANGLE_CERVICAL_FLEXO) * Mathf.Deg2Rad;
        float azimuthalAngle = Random.Range(-GS.ANGLE_ROTATION_LEFT, GS.ANGLE_ROTATION_RIGHT) * Mathf.Deg2Rad;
        Vector3 position;
        position.x = radius * Mathf.Sin(azimuthalAngle);
        position.y = radius * Mathf.Sin(polarAngle);
        position.z = radius * Mathf.Cos(azimuthalAngle) * Mathf.Cos(polarAngle);
        return position;
    }

    private RandomMeteoriteData GetRandomMeteoriteData()
    {
        RandomMeteoriteData rmd = new RandomMeteoriteData();
        rmd.SpawnPosition = GetMeteoriteSpawnPoint(1);
        rmd.ChanceToCross = Random.value;
        rmd.Type = Random.Range(0, MeteoritesPrefabs.Length);
        return rmd;
    }

    public void MeteoriteTargetingComplete(Meteorite meteorite)
    {
        /*
        ScoreLast = meteorite.GetScore(true);
        ScoreTotal += ScoreLast;
        CountSuccess++;
        float score_max = meteorite.md.ScoreMax;
        float score_factor = Mathf.Round (1000 * ScoreLast / score_max) / 1000;
        ScoreTrackList.Add(score_factor);
        Log.Info($"{ScoreLast} / {score_max}, f: {score_factor}");
        HUDManager.Instance.ResetSlider();
        HUDManager.Instance.setExtraData($"{ScoreLast} / {score_max}, f: {score_factor}");
        DataManager.Instance.saveMeteorite(meteorite);
        */
        saveMeteoriteData(meteorite, true);
        DestroyMeteoriteAndActivateExplosion(meteorite.gameObject);

        if (CurrentGameState == GameState.Running)
        {
            // Check if advance to next level
            if (ScoreTrackList.Count >= GS.LEVEL_ADVANCE_MIN_NUMBER_METEORITES)
            {
                float avg;
                if (GS.LEVEL_ADVANCE_MODE == GameSettings.LevelAdvanceMode.Average)
                {
                    avg = ScoreTrackList.Average();
                } else if (GS.LEVEL_ADVANCE_MODE == GameSettings.LevelAdvanceMode.LastAverage)
                {
                    avg = ScoreTrackList.GetRange(ScoreTrackList.Count - GS.LEVEL_ADVANCE_MIN_NUMBER_METEORITES, GS.LEVEL_ADVANCE_MIN_NUMBER_METEORITES).Average();
                } else
                {
                    ScoreTrackList.Sort((a, b) => b.CompareTo(a));
                    if (GS.LEVEL_ADVANCE_MODE == GameSettings.LevelAdvanceMode.BestAverage)
                    {
                        avg = ScoreTrackList.GetRange(0, GS.LEVEL_ADVANCE_MIN_NUMBER_METEORITES).Average();
                    }
                    else // MidAverage
                    {
                        avg = ScoreTrackList.GetRange((ScoreTrackList.Count - GS.LEVEL_ADVANCE_MIN_NUMBER_METEORITES) / 2, GS.LEVEL_ADVANCE_MIN_NUMBER_METEORITES).Average();
                    }
                }
                if (avg >= GS.LEVEL_ADVANCE_MIN_SCORE_AVERAGE)
                {
                    Log.Info($"Level advanced!: {ScoreTrackList.Count} elements, {avg} average");
                    ScoreTrackList.Clear();
                    LevelCurrent++;
                    HUDManager.Instance.UpdateText();
                }
                else
                {
                    Log.Info($"Level didn't advance: {ScoreTrackList.Count} elements, {avg} average");
                    HUDManager.Instance.setExtraData(avg.ToString());
                }
            }
            SpawnMeteorite();
        }
        else
        {
            EndGame();
        }
    }

    public void ActivateShield(Meteorite meteorite)
    {
        saveMeteoriteData(meteorite, false);
        DestroyMeteoriteAndActivateExplosion(meteorite.gameObject);
        /*
        ScoreLast = meteorite.GetScore(false);
        ScoreTotal += ScoreLast;
        CountFailed++;
        Log.Info($"Shield destroyed meteorite for {ScoreLast} points.");
        ScoreTrackList.Add(ScoreLast);
        */
        // Note: Meteorite destruction by shield cannot activate level advancement.
        switch (CurrentGameState)
        {
            case GameState.Running:
                SpawnMeteorite();
                break;
            case GameState.Ending:
                EndGame();
                break;
            default:
                Log.Error("Game should have ended already!");
                break;
        }
    }

    private void saveMeteoriteData(Meteorite meteorite, bool hasBeenDestroyedByPlayer)
    {
        ScoreLast = meteorite.GetScore(hasBeenDestroyedByPlayer);
        ScoreTotal += ScoreLast;
        if (hasBeenDestroyedByPlayer )
        {
            CountSuccess++;
            Log.Info($"Meteorite destroyed by player for {ScoreLast} points.");
        } else
        {
            CountFailed++;
            Log.Info($"Shield destroyed meteorite for {ScoreLast} points.");
        }
        float score_max = meteorite.md.ScoreMax;
        float score_factor = Mathf.Round(1000 * ScoreLast / score_max) / 1000;
        ScoreTrackList.Add(score_factor);
        Log.Info($"{ScoreLast} / {score_max}, f: {score_factor}");
        Log.Info(String.Join(",", ScoreTrackList));
        HUDManager.Instance.ResetSlider();
        HUDManager.Instance.setExtraData($"{ScoreLast} / {score_max}, f: {score_factor}");
        DataManager.Instance.saveMeteorite(meteorite);
    }

    private void DestroyMeteoriteAndActivateExplosion(GameObject meteorite)
    {
        Vector3 target = meteorite.transform.position;
        Vector3 origin = target.y > 0 ? LaserTopPosition : LaserBottomPosition;
        LaserLR.SetPosition(0, origin);
        LaserLR.SetPosition(1, target);
        LaserGO.SetActive(true);
        StartCoroutine(HideLaser());
        AudioManager.Instance.playLaser(origin);
        AudioManager.Instance.playExplosion(target);
        GameObject explosionGO = Instantiate(Explosion, target, Quaternion.identity);
        Destroy(meteorite);
        Destroy(explosionGO, 1f);
    }

    IEnumerator HideLaser()
    {
        yield return new WaitForSeconds(.6f);
        LaserGO.SetActive(false);
    }

    private void EndGame()
    {
        CurrentGameState = GameState.SavingGame;
        HUDManager.Instance.DeleteText();
        EndPanel_TMP.text = $"<b>¡Partida terminada!</b>\n<size=140%>{ScoreTotal} puntos</size>\nMeteoritos destruidos: {CountSuccess}\nMeteoritos fallados: {CountFailed}\nNivel: {LevelCurrent}";
        EndPanel.SetActive(true);
        DataManager.Instance.endSession();
        CurrentGameState = GameState.Ended;
    }

    private IEnumerator CountDownToStart()
    {
        EndPanel.SetActive(true);
        // Espera hasta que el instructor pulse el botón para empezar
        while (CurrentGameState == GameState.Initial)
        {
            yield return new WaitForSeconds(1);
        }
        if (PLAY_INTRO)
        {
            // Muestra el texto de introducción
            AudioManager.Instance.playInstructions();
            for (int i = 0; i < TEXT_INSTRUCTIONS.Length; i++)
            {
                EndPanel_TMP.text = TEXT_INSTRUCTIONS[i];
                yield return new WaitForSeconds(TEXT_INSTRUCTIONS_DELAY[i+1] - TEXT_INSTRUCTIONS_DELAY[i]);
            }
            // Muestra la cuenta atrás
            for (int i = TEXT_INSTRUCTIONS_COUNTDOWN; i > 0; i--)
            {
                EndPanel_TMP.text = "\n<size=400%>" + i + "</size>";
                yield return new WaitForSeconds(1);
            }
        }
        AudioManager.Instance.playBackgroudMusic();
        EndPanel.SetActive(false);
        CurrentGameState = GameState.Running;
        SpawnInitialMeteorites();
    }

    private void OnDestroy()
    {
        Debug.Log("Game Manager Destroyed");
    }

    public static void DeleteInstance()
    {
        Destroy(Instance);
        Instance = null;
    }
}