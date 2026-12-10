using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using Unity.Logging;

public class DataManager : MonoBehaviour
{
    public static DataManager Instance { get; private set; }
    private Camera Camera;
    private SessionData sessionData;
    private string fileDate;
    private bool recordData;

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
            sessionData = new SessionData();
            sessionData.time = Time.realtimeSinceStartup;
        }
    }

    // Start is called before the first frame update
    void Start()
    {
        Camera = GameManager.Instance.Camera;
        DateTime dt = DateTime.Now;
        fileDate = dt.Year + dt.Month.ToString("00") + dt.Day.ToString("00") + "_"
                + dt.Hour.ToString("00") + dt.Minute.ToString("00") + dt.Second.ToString("00") + "_";
        sessionData.settings = new GameSettingsData(GameManager.Instance.GS);
        sessionData.GAME_VERSION = GameManager.Instance.GAME_VERSION;
        sessionData.DEVICE_ID = SystemInfo.deviceUniqueIdentifier;
        recordData = false;
    }

    // Update is called once per frame
    void Update()
    {
        if (recordData)
        {
            sessionData.CameraDataList.Add(new CameraData(Time.realtimeSinceStartup, Camera.transform.position, Camera.transform.rotation));
        }
    }

    public void saveMeteorite(Meteorite meteorite)
    {
        sessionData.MeteoriteList.Add(meteorite.md);
    }

    public void startSession()
    {
        recordData = true;
    }

    public void endSession()
    {
        sessionData.finalScore = GameManager.Instance.ScoreTotal;
        float tmpTime = Time.realtimeSinceStartup;
        WriteToFile("session.json", JsonUtility.ToJson(sessionData));
        Log.Info($"La operación de guardado ha tardado: {Time.realtimeSinceStartup - tmpTime} s.");
    }

    private void WriteToFile(string filename, string data)
    {
        string fullPath = Path.Combine(Application.persistentDataPath, fileDate + filename);
        try
        {
            File.WriteAllText(fullPath, data);
            Log.Info($"Fichero guardado correctamente en: {fullPath}");
        }
        catch (Exception e)
        {
            Log.Error("Error al guardar el fichero en: " + fullPath + " con el error " + e);
        }
    }

    public static void DeleteInstance()
    {
        Destroy(Instance);
        Instance = null;
    }
}

[System.Serializable]
public class SessionData
{
    public string GAME_VERSION;
    public string DEVICE_ID;
    public float time;
    public int finalScore;
    public GameSettingsData settings;
    public List<CameraData> CameraDataList;
    public List<MeteoriteData> MeteoriteList;

    public SessionData()
    {        
        CameraDataList = new List<CameraData>();
        MeteoriteList = new List<MeteoriteData>();
    }
}

[System.Serializable]
public class CameraData
{
    public float ts;
    public Vector3 p;
    public Quaternion r;

    public CameraData(float timestamp, Vector3 position, Quaternion rotation)
    {
        this.ts = timestamp;
        this.p = position;
        this.r = rotation;
    }

    public string ToCSV()
    {
        return $"{ts};{p.x};{p.y};{p.z};{r.x};{r.y};{r.z}";
    }
}

/*
 * Este es un duplicado de GameSettings porque he sido incapaz de serializarlo cuando está dentro de SessionData,
 * aunque sí se puede serializar de forma aislada.
 */

[System.Serializable]
public class GameSettingsData
{
    public float ANGLE_ROTATION_RIGHT;
    public float ANGLE_ROTATION_LEFT;
    public float ANGLE_CERVICAL_FLEXO;
    public float ANGLE_CERVICAL_EXTENSION;

    public float DISTANCE_DEFAULT;
    public float DISTANCE_FACTOR;
    public float SPEED_DEFAULT;
    public float SPEED_FACTOR;
    public float SCALE_DEFAULT;
    public float SCALE_FACTOR;

    public float CROSSING_FACTOR_START;
    public float CROSSING_FACTOR_INCREASE;
    public float CROSSING_FACTOR_MAX;

    public int LEVEL_ADVANCE_MIN_NUMBER_METEORITES;
    public float LEVEL_ADVANCE_MIN_SCORE_AVERAGE;
    public float GAME_DURATION;
    public float INITIAL_NUMBER_METEORITES;
    public int RANDOM_SEED;

    public float SHIELD_POSITION_Z;
    public float SCORE_DEFAULT;
    public float SCORE_FACTOR;
    public float SCORE_CROSSING_MODIFIER;
    public float TIME_COYOTE;
    public float TIME_TARGETING;
    public float TIME_TARGETING_EXTRA;

    public GameSettingsData(GameSettings gameSettings)
    {
        ANGLE_ROTATION_RIGHT = gameSettings.ANGLE_ROTATION_RIGHT;
        ANGLE_ROTATION_LEFT = gameSettings.ANGLE_ROTATION_LEFT;
        ANGLE_CERVICAL_FLEXO = gameSettings.ANGLE_CERVICAL_FLEXO;
        ANGLE_CERVICAL_EXTENSION = gameSettings.ANGLE_CERVICAL_EXTENSION;

        DISTANCE_DEFAULT = gameSettings.DISTANCE_DEFAULT;
        DISTANCE_FACTOR = gameSettings.DISTANCE_FACTOR;
        SPEED_DEFAULT = gameSettings.SPEED_DEFAULT;
        SPEED_FACTOR = gameSettings.SPEED_FACTOR;
        SCALE_DEFAULT = gameSettings.SCALE_DEFAULT;
        SCALE_FACTOR = gameSettings.SCALE_FACTOR;

        CROSSING_FACTOR_START = gameSettings.CROSSING_FACTOR_START;
        CROSSING_FACTOR_INCREASE = gameSettings.CROSSING_FACTOR_INCREASE;
        CROSSING_FACTOR_MAX = gameSettings.CROSSING_FACTOR_MAX;

        LEVEL_ADVANCE_MIN_NUMBER_METEORITES = gameSettings.LEVEL_ADVANCE_MIN_NUMBER_METEORITES;
        LEVEL_ADVANCE_MIN_SCORE_AVERAGE = gameSettings.LEVEL_ADVANCE_MIN_SCORE_AVERAGE;
        GAME_DURATION = gameSettings.GAME_DURATION;
        INITIAL_NUMBER_METEORITES = gameSettings.INITIAL_NUMBER_METEORITES;
        RANDOM_SEED = gameSettings.RANDOM_SEED;

        SHIELD_POSITION_Z = gameSettings.SHIELD_POSITION_Z;
        SCORE_DEFAULT = gameSettings.SCORE_DEFAULT;
        SCORE_FACTOR = gameSettings.SCORE_FACTOR;
        SCORE_CROSSING_MODIFIER = gameSettings.SCORE_CROSSING_MODIFIER;
        TIME_COYOTE = gameSettings.TIME_COYOTE;
        TIME_TARGETING = gameSettings.TIME_TARGETING;
        TIME_TARGETING_EXTRA = gameSettings.TIME_TARGETING_EXTRA;
    }
}