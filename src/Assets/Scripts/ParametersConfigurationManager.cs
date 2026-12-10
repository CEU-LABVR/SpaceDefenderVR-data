using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class ParametersConfigurationManager : MonoBehaviour
{
    public GameSettings gameSettings;

    public TMP_InputField DISTANCE_DEFAULT;
    public TMP_InputField DISTANCE_FACTOR;
    public TMP_InputField SPEED_DEFAULT;
    public TMP_InputField SPEED_FACTOR;
    public TMP_InputField SCALE_DEFAULT;
    public TMP_InputField SCALE_FACTOR;
    public TMP_InputField CROSSING_FACTOR_START;
    public TMP_InputField CROSSING_FACTOR_INCREASE;
    public TMP_InputField CROSSING_FACTOR_MAX;

    public TMP_InputField LEVEL_ADVANCE_MIN_NUMBER_METEORITES;
    public TMP_InputField LEVEL_ADVANCE_MIN_SCORE_AVERAGE;
    public TMP_InputField GAME_DURATION;
    public TMP_InputField INITIAL_NUMBER_METEORITES;
    public TMP_InputField ANGLE_ROTATION_RIGHT;
    public TMP_InputField ANGLE_ROTATION_LEFT;
    public TMP_InputField ANGLE_CERVICAL_FLEXO;
    public TMP_InputField ANGLE_CERVICAL_EXTENSION;

    public TMP_InputField SCORE_DEFAULT;
    public TMP_InputField SCORE_FACTOR;
    public TMP_InputField SCORE_CROSSING_MODIFIER;
    public TMP_InputField TIME_COYOTE;
    public TMP_InputField TIME_TARGETING;
    public TMP_InputField TIME_TARGETING_EXTRA;
    public TMP_InputField RANDOM_SEED;

    public TMP_Dropdown LEVEL_ADVANCE_MODE;

    // Start is called before the first frame update
    void Start()
    {
        gameSettings.Reset();
        DISTANCE_DEFAULT.text = gameSettings.DISTANCE_DEFAULT.ToString();
        DISTANCE_FACTOR.text = gameSettings.DISTANCE_FACTOR.ToString();
        SPEED_DEFAULT.text = gameSettings.SPEED_DEFAULT.ToString();
        SPEED_FACTOR.text = gameSettings.SPEED_FACTOR.ToString();
        SCALE_DEFAULT.text = gameSettings.SCALE_DEFAULT.ToString();
        SCALE_FACTOR.text = gameSettings.SCALE_FACTOR.ToString();
        CROSSING_FACTOR_START.text = gameSettings.CROSSING_FACTOR_START.ToString();
        CROSSING_FACTOR_INCREASE.text = gameSettings.CROSSING_FACTOR_INCREASE.ToString();
        CROSSING_FACTOR_MAX.text = gameSettings.CROSSING_FACTOR_MAX.ToString();

        LEVEL_ADVANCE_MIN_NUMBER_METEORITES.text = gameSettings.LEVEL_ADVANCE_MIN_NUMBER_METEORITES.ToString();
        LEVEL_ADVANCE_MIN_SCORE_AVERAGE.text = gameSettings.LEVEL_ADVANCE_MIN_SCORE_AVERAGE.ToString();
        GAME_DURATION.text = gameSettings.GAME_DURATION.ToString();
        INITIAL_NUMBER_METEORITES.text = gameSettings.INITIAL_NUMBER_METEORITES.ToString();
        ANGLE_ROTATION_RIGHT.text = gameSettings.ANGLE_ROTATION_RIGHT.ToString();
        ANGLE_ROTATION_LEFT.text = gameSettings.ANGLE_ROTATION_LEFT.ToString();
        ANGLE_CERVICAL_FLEXO.text = gameSettings.ANGLE_CERVICAL_FLEXO.ToString();
        ANGLE_CERVICAL_EXTENSION.text = gameSettings.ANGLE_CERVICAL_EXTENSION.ToString();
        DISTANCE_DEFAULT.text = gameSettings.DISTANCE_DEFAULT.ToString();

        SCORE_DEFAULT.text = gameSettings.SCORE_DEFAULT.ToString();
        SCORE_FACTOR.text = gameSettings.SCORE_FACTOR.ToString();
        SCORE_CROSSING_MODIFIER.text = gameSettings.SCORE_CROSSING_MODIFIER.ToString();
        TIME_COYOTE.text = gameSettings.TIME_COYOTE.ToString();
        TIME_TARGETING.text = gameSettings.TIME_TARGETING.ToString();
        TIME_TARGETING_EXTRA.text = gameSettings.TIME_TARGETING_EXTRA.ToString();
        RANDOM_SEED.text = gameSettings.RANDOM_SEED.ToString();
        DISTANCE_DEFAULT.text = gameSettings.DISTANCE_DEFAULT.ToString();


    }

    public void StartGame()
    {
        gameSettings.DISTANCE_DEFAULT = float.Parse(DISTANCE_DEFAULT.text);
        gameSettings.DISTANCE_FACTOR = float.Parse(DISTANCE_FACTOR.text);
        gameSettings.SPEED_DEFAULT = float.Parse(SPEED_DEFAULT.text);
        gameSettings.SPEED_FACTOR = float.Parse(SPEED_FACTOR.text);
        gameSettings.SCALE_DEFAULT = float.Parse(SCALE_DEFAULT.text);
        gameSettings.SCALE_FACTOR = float.Parse(SCALE_FACTOR.text);
        gameSettings.CROSSING_FACTOR_START = float.Parse(CROSSING_FACTOR_START.text);
        gameSettings.CROSSING_FACTOR_INCREASE = float.Parse(CROSSING_FACTOR_INCREASE.text);
        gameSettings.CROSSING_FACTOR_MAX = float.Parse(CROSSING_FACTOR_MAX.text);

        gameSettings.LEVEL_ADVANCE_MIN_NUMBER_METEORITES = int.Parse(LEVEL_ADVANCE_MIN_NUMBER_METEORITES.text);
        gameSettings.LEVEL_ADVANCE_MIN_SCORE_AVERAGE = float.Parse(LEVEL_ADVANCE_MIN_SCORE_AVERAGE.text);
        gameSettings.GAME_DURATION = float.Parse(GAME_DURATION.text);
        gameSettings.INITIAL_NUMBER_METEORITES = float.Parse(INITIAL_NUMBER_METEORITES.text);
        gameSettings.ANGLE_ROTATION_RIGHT = float.Parse(ANGLE_ROTATION_RIGHT.text);
        gameSettings.ANGLE_ROTATION_LEFT = float.Parse(ANGLE_ROTATION_LEFT.text);
        gameSettings.ANGLE_CERVICAL_FLEXO = float.Parse(ANGLE_CERVICAL_FLEXO.text);
        gameSettings.ANGLE_CERVICAL_EXTENSION = float.Parse(ANGLE_CERVICAL_EXTENSION.text);
        gameSettings.DISTANCE_DEFAULT = float.Parse(DISTANCE_DEFAULT.text);

        gameSettings.SCORE_DEFAULT = float.Parse(SCORE_DEFAULT.text);
        gameSettings.SCORE_FACTOR = float.Parse(SCORE_FACTOR.text);
        gameSettings.SCORE_CROSSING_MODIFIER = float.Parse(SCORE_CROSSING_MODIFIER.text);
        gameSettings.TIME_COYOTE = float.Parse(TIME_COYOTE.text);
        gameSettings.TIME_TARGETING = float.Parse(TIME_TARGETING.text);
        gameSettings.TIME_TARGETING_EXTRA = float.Parse(TIME_TARGETING_EXTRA.text);
        gameSettings.RANDOM_SEED = int.Parse(RANDOM_SEED.text);
        gameSettings.DISTANCE_DEFAULT = float.Parse(DISTANCE_DEFAULT.text);

        gameSettings.LEVEL_ADVANCE_MODE = (GameSettings.LevelAdvanceMode) LEVEL_ADVANCE_MODE.value;
        
        SceneManager.LoadScene("MainGame");
    }
}
