using System;
using System.Collections;
using Unity.Mathematics;
using UnityEngine;

public class SoundManager : MonoBehaviour
{
    [Header("References")]
    [SerializeField] AudioSource audioSource;

    [SerializeField] AudioClip baseHit;
    [SerializeField] AudioClip brawlerShoot;
    [SerializeField] AudioClip enemyDie;
    [SerializeField] AudioClip enemyExplode;
    [SerializeField] AudioClip enemyHit;
    [SerializeField] AudioClip enemyShoot;
    [SerializeField] AudioClip gameLose;
    [SerializeField] AudioClip gameWin;
    [SerializeField] AudioClip gongerAttack;
    [SerializeField] AudioClip seekerShoot;
    [SerializeField] AudioClip towerDie;
    [SerializeField] AudioClip towerHit;
    [SerializeField] AudioClip towerPlace;

    public static SoundManager main;

    AudioClip[] soundEffects;

    void Awake()
    {
        main = this;
    }

    void Start()
    {
        // Imposta l'array di effetti sonori
        soundEffects = new AudioClip[]
        {
            baseHit,
            brawlerShoot,
            enemyDie,
            enemyExplode,
            enemyHit,
            enemyShoot,
            gameLose,
            gameWin,
            gongerAttack,
            seekerShoot,
            towerDie,
            towerHit,
            towerPlace
        };
    }

    public enum SoundEffect
    {
        BaseHit,
        BrawlerShoot,
        EnemyDie,
        EnemyExplode,
        EnemyHit,
        EnemyShoot,
        GameLose,
        GameWin,
        GongerAttack,
        SeekerShoot,
        TowerDie,
        TowerHit,
        TowerPlace
    }

    // Emette suono in base al elemento dell'enum passato
    public void PlaySound(SoundEffect soundEffect)
    {
        audioSource.PlayOneShot(soundEffects[(int)soundEffect]);
    }
}
