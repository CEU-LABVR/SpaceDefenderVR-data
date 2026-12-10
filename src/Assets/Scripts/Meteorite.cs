using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;
using Random = UnityEngine.Random;
using Unity.Logging;

public class Meteorite : MonoBehaviour
{
    public MeteoriteData md = new MeteoriteData();

    public float TimeTargeting { get; private set; }
    private float TimeLastTargeted;
    private bool isBeingTargeted;
    private GameSettings GS;
    private float maxTimeTargeted;
    private int level;
    private readonly float TORQUE = .2f;

    void Start()
    {
        md.TimeInitial = Time.realtimeSinceStartup;
        Log.Info("{this}", this);
        md.InitialPosition = this.transform.position;
        maxTimeTargeted = 0;
    }

    public void Configure(GameSettings GS, Vector3 target, float speed, float speedFactor, float scaleFactor, float distanceFactor, bool isCrossing, float TimeTargetingMax, int level)
    {
        this.GS = GS;
        this.md.Target = target;
        this.md.Speed = speed;
        this.md.TimeTargetingMax = TimeTargetingMax;
        TimeTargeting = 0;
        isBeingTargeted = false;
        md.hasBeenDestroyedByPlayer = false;
        this.md.level = level;
        this.md.ScaleFactor = scaleFactor;
        this.transform.localScale *= scaleFactor;
        this.md.isCrossing = isCrossing;
        Rigidbody rigidbody = this.GetComponent<Rigidbody>();
        rigidbody.AddForce(Vector3.Normalize(target - this.transform.position) * speed, ForceMode.VelocityChange);
        rigidbody.AddTorque(Random.Range(-TORQUE, TORQUE), Random.Range(-TORQUE, TORQUE), Random.Range(-TORQUE, TORQUE), ForceMode.VelocityChange);

        this.md.InitialDistanceFromPlayer = Vector3.Distance(this.transform.position, target);
        md.ScoreMax = Math.Max(1,(int)(speedFactor * GS.SCORE_DEFAULT * distanceFactor * (isCrossing ? GS.SCORE_CROSSING_MODIFIER : 1) / scaleFactor));
        HUDManager.Instance.SetTargetMeteorite(this);
    }

    public void StartTargeting()
    {
        isBeingTargeted = true;
    }

    public void StopTargeting()
    {
        maxTimeTargeted = Math.Max(TimeTargeting, maxTimeTargeted);
        Log.Debug("Stopped targeting at " + maxTimeTargeted);
        isBeingTargeted = false;
    }

    public int GetScore(bool hasBeenDestroyedByPlayer)
    {
        md.hasBeenDestroyedByPlayer = hasBeenDestroyedByPlayer;
        md.TimeEnd = Time.realtimeSinceStartup;
        float ExtraTimeUsed = Mathf.Max(0, md.TimeEnd - md.TimeInitial - md.TimeTargetingMax - GS.TIME_TARGETING_EXTRA);
        md.Score = (int)(Mathf.Max(1, md.ScoreMax * ( 1 - GS.SCORE_FACTOR * ExtraTimeUsed)) * maxTimeTargeted / md.TimeTargetingMax);
        return md.Score;
    }

    private void Update()
    {
        if (isBeingTargeted)
        {
            TimeTargeting += Time.deltaTime;
            if (TimeTargeting >= md.TimeTargetingMax)
            {
                maxTimeTargeted = md.TimeTargetingMax;
                GameManager.Instance.MeteoriteTargetingComplete(this);
            } else
            {
                TimeLastTargeted = Time.realtimeSinceStartup;
            }
        } else
        {
            if (TimeTargeting > 0)
            {
                if (GS.TIME_COYOTE >= 0)
                {
                    if (Time.realtimeSinceStartup - TimeLastTargeted  > GS.TIME_COYOTE)
                    {
                        TimeTargeting = 0;
                    }
                } else
                {
                    TimeTargeting -= Time.deltaTime;
                    TimeTargeting = Math.Max(0, TimeTargeting);
                }
            }
        }
        if (transform.position.z < GS.SHIELD_POSITION_Z)
        {
            md.TimeEnd = Time.realtimeSinceStartup;
            md.Score = 0;
            DataManager.Instance.saveMeteorite(this);
            GameManager.Instance.ActivateShield(this);
        }
    }

    public override string ToString()
    {
        return $"{name}:\n Speed {md.Speed}\n InitialDistanceFromPlayer {md.InitialDistanceFromPlayer}\n Target {md.Target}\n ScoreMax {md.ScoreMax}\n ScaleModifier {md.ScaleFactor}";
    }
}


[System.Serializable]
public class MeteoriteData
{
    public float Speed;
    public float InitialDistanceFromPlayer;
    public Vector3 InitialPosition;
    public Vector3 Target;
    public int ScoreMax;
    public int Score;
    public float TimeTargetingMax;
    public float ScaleFactor;
    public float TimeInitial;
    public float TimeEnd;
    public bool isCrossing;
    public int level;
    public bool hasBeenDestroyedByPlayer;
}