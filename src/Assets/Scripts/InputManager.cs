using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using Unity.Logging;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using static GameManager;

public class InputManager : MonoBehaviour
{
    public static InputManager Instance { get; private set; }
    public InputActionReference RightHandPrimaryButton;
    public InputActionReference RightHandSecondaryButton;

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

            RightHandPrimaryButton.action.performed += RightHandPrimaryButtonPressed;
            RightHandSecondaryButton.action.performed += RightHandSecondaryButtonHolded;
        }
    }

    private void RightHandPrimaryButtonPressed(InputAction.CallbackContext context)
    {
        Log.Debug("Primary Button Pressed");
        if (GameManager.Instance.CurrentGameState == GameState.Initial)
        {
            GameManager.Instance.CurrentGameState = GameState.Setup;
            DataManager.Instance.startSession();
        }
    }

    private void RightHandSecondaryButtonHolded(InputAction.CallbackContext context)
    {
        Log.Debug("Secondary Button Holded");
        if (GameManager.Instance.CurrentGameState == GameState.Ended
            || GameManager.Instance.CurrentGameState == GameState.Initial)
        {
            GameManager.DeleteInstance();
            AudioManager.DeleteInstance();
            DataManager.DeleteInstance();
            HUDManager.DeleteInstance();
            RightHandPrimaryButton.action.started -= RightHandPrimaryButtonPressed;
            RightHandSecondaryButton.action.started -= RightHandSecondaryButtonHolded;
            DeleteInstance();
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
    }

    public static void DeleteInstance()
    {
        Destroy(Instance);
        Instance = null;
    }
}
