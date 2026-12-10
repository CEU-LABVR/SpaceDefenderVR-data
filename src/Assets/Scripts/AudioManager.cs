using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SocialPlatforms.Impl;
using UnityEngine.UIElements;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioSource spaceAudioSource;
    [SerializeField] private AudioClip clipExplosion;
    [SerializeField] private AudioClip clipLaser;
    [SerializeField] private AudioClip clipInstructions;
    private static readonly Vector3 instructionsSource = new Vector3(0,2,1);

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
        }
    }

    public void playBackgroudMusic()
    {
        spaceAudioSource.Play();
    }

    public void playExplosion(Vector3 position)
    {
        audioSource.transform.position = position;
        audioSource.PlayOneShot(clipExplosion);
    }

    public void playLaser(Vector3 position)
    {
        AudioSource.PlayClipAtPoint(clipLaser, position);
    }

    public void playInstructions()
    {
        AudioSource.PlayClipAtPoint(clipInstructions, instructionsSource, 1f);
    }

    public static void DeleteInstance()
    {
        Destroy(Instance);
        Instance = null;
    }
}
