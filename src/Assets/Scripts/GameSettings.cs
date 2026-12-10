using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu]
public class GameSettings : ScriptableObject
{
    public enum LevelAdvanceMode { Average, LastAverage, BestAverage, MidAverage };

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

    public LevelAdvanceMode LEVEL_ADVANCE_MODE;

    public void Reset()
    {
        ANGLE_ROTATION_RIGHT = 45;
        ANGLE_ROTATION_LEFT = 45;
        ANGLE_CERVICAL_FLEXO = 45;
        ANGLE_CERVICAL_EXTENSION = 35;

        DISTANCE_DEFAULT = 40;
        DISTANCE_FACTOR = 1.1f;
        SPEED_DEFAULT = 4;
        SPEED_FACTOR = 1.2f;
        SCALE_DEFAULT = 1;
        SCALE_FACTOR = .95f;

        CROSSING_FACTOR_START = .3f;
        CROSSING_FACTOR_INCREASE = .1f;
        CROSSING_FACTOR_MAX = .9f;

        LEVEL_ADVANCE_MIN_NUMBER_METEORITES = 5;
        LEVEL_ADVANCE_MIN_SCORE_AVERAGE = .9f;
        GAME_DURATION = 240;
        INITIAL_NUMBER_METEORITES = 1;
        RANDOM_SEED = 0;

        SHIELD_POSITION_Z = 2;
        SCORE_DEFAULT = 100;
        SCORE_FACTOR = .05f;
        SCORE_CROSSING_MODIFIER = 1.2f;
        TIME_COYOTE = .4f;
        TIME_TARGETING = 3;
        TIME_TARGETING_EXTRA = .5f;
    }
}
