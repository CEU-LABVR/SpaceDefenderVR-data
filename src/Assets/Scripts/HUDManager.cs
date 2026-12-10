using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.UIElements;
using Unity.Logging;
using Slider = UnityEngine.UI.Slider;
using UnityEngine.XR;

public class HUDManager : MonoBehaviour
{
    public static HUDManager Instance { get; private set; }
    public GameObject TargetIconPrefab;
    public GameObject ArrowIconPrefab;

    private Slider Slider;
    private Canvas MainCanvas;
    private RectTransform CanvasRT;
    private TMP_Text ScoreText;
    private int Seconds;
    private Meteorite targetMeteorite;
    private GameObject targetIcon;
    private Camera Camera;
    private bool isInside;
    private Vector2 CameraCenterPoint;
    private float ARROW_DISTANCE = 200;
    private string ExtraData;

    // Start is called before the first frame update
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
            MainCanvas = GetComponent<Canvas>();
            ScoreText = GetComponentInChildren<TMP_Text>();
            Slider = GetComponentInChildren<Slider>();
            CanvasRT = MainCanvas.GetComponent<RectTransform>();
        }
    }

    private void Start()
    {
        Camera = GameManager.Instance.Camera;
        CameraCenterPoint = new Vector2(Camera.pixelWidth / 2, Camera.pixelHeight / 2);
        Log.Info("Camera size: " + Camera.pixelWidth + " ; " + Camera.pixelHeight);
        UpdateText();
    }

    private void Update()
    {
        if (targetMeteorite != null)
        {
            float dot = Vector3.Dot(Camera.transform.forward, targetMeteorite.transform.position); // Tmp bugfix cuándo la cámara se aleja del target
            Vector2 screenPoint = Mathf.Sign(dot) * GameManager.Instance.Camera.WorldToScreenPoint(targetMeteorite.transform.position);
            RectTransformUtility.ScreenPointToLocalPointInRectangle(CanvasRT, screenPoint, Camera, out Vector2 localPoint);
            if(Mathf.Abs(localPoint.x) <= CameraCenterPoint.x * 2 / 3 && Mathf.Abs(localPoint.y) <= CameraCenterPoint.x * 2 / 3)
            {
                // Inside Screen
                if(!isInside || targetIcon == null)
                {
                    Destroy(targetIcon);
                    isInside = true;
                    targetIcon = Instantiate(TargetIconPrefab, new Vector2(0, 0), Quaternion.identity);
                    targetIcon.transform.SetParent(MainCanvas.transform, false);
                }
                targetIcon.transform.localPosition = localPoint;
                //targetIcon.transform.Rotate(0, 0, Time.deltaTime * 30);
            } else
            {
                // Outside Screen
                if (isInside || targetIcon == null)
                {
                    Destroy(targetIcon);
                    isInside = false;
                    targetIcon = Instantiate(ArrowIconPrefab, new Vector2(0, 0), Quaternion.identity);
                    targetIcon.transform.SetParent(MainCanvas.transform, false);
                }
                localPoint.Normalize();
                targetIcon.transform.localPosition = localPoint * ARROW_DISTANCE;
                float angle = Mathf.Atan2(localPoint.y, localPoint.x) * Mathf.Rad2Deg;
                targetIcon.transform.localRotation = Quaternion.Euler(0,0, angle);
            }
            if (Vector2.Distance(screenPoint, CameraCenterPoint) < 100)
            {
                targetMeteorite = null;
                Destroy(targetIcon);
            }
        }
        if (GameManager.Instance.isTargeting) {
            Slider.value = GameManager.Instance.currentTarget.TimeTargeting / GameManager.Instance.currentTarget.md.TimeTargetingMax;
        }
    }

    public void SetTime(int seconds)
    {
        this.Seconds = seconds;
        UpdateText();
    }

    public void setExtraData(string text)
    {
        ExtraData = text;
        UpdateText();
    }

    public void DeleteText()
    {
        ScoreText.text = "";
    }

    public void SetTargetMeteorite(Meteorite meteorite)
    {
        Destroy(targetIcon);
        targetMeteorite = meteorite;
        targetIcon = null;
    }

    public void ResetSlider()
    {
        Slider.value = 0;
    }

    public void UpdateText()
    {
        ScoreText.text = $"<b>TOTAL: {GameManager.Instance.ScoreTotal}</b>\nÚltimo: {GameManager.Instance.ScoreLast}\n" +
            $"Destruidos: {GameManager.Instance.CountSuccess}\nFallados: {GameManager.Instance.CountFailed}\nNivel: {GameManager.Instance.LevelCurrent}\nTiempo: {Seconds}\n" +
            $"<size=60%>{ExtraData}</size>";
    }

    public static void DeleteInstance()
    {
        Destroy(Instance);
        Instance = null;
    }
}
