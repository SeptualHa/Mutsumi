using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Windows;


public class GuitarOto : MonoBehaviour
{
    public static GuitarOto Instance;
    public GuitarEffect guitarEffect;

    private Animator animator;

    [SerializeField] private AudioSource mainAudioSource;
    [SerializeField] private AudioSource lingerAudioSource;
    [SerializeField] private AudioSource burstAudioSource;
    [SerializeField] private int musicIndex;
    [SerializeField] private Vector2 tuneDirection;

    [Space]
    [SerializeField] List<ParticleSystem> musicParticles = new List<ParticleSystem>();
    public GameObject TestObj;
    public Vector3[] positions = new Vector3[10];

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(this);

        animator = GetComponent<Animator>();

        ResetMusicIndex();
    }

    public void CheckPlayOto()
    {
        /* 没有作用
         * if (UnityEngine.Input.GetKeyDown(KeyCode.Keypad9))
        {
            Debug.Log("GetKeyDown");
            InputController.Instance.MusicIndex = 13;
        }*/

        if(InputController.Instance.MusicIndex == 0)
        {
            /* 停止弹奏声音 */
            musicIndex = InputController.Instance.MusicIndex;
            StopPlay();
            return;
        }
        if(InputController.Instance.MusicIndex == musicIndex && InputController.Instance.TuneDirection == tuneDirection)
        {
            /* 保持旧的声音 */
            return;
        }

        /* 弹奏新的声音 */
        musicIndex = InputController.Instance.MusicIndex;
        tuneDirection = InputController.Instance.TuneDirection;

        PlayPlayGuitarAnimation();

        int page, flat;
        int index;

        page = (int)tuneDirection.x + 1;
        flat = (int)tuneDirection.y;
        index = musicIndex + flat + 12 * page;

        SetOtoType((EGuitarOtoType)index);
        PlayParticle();

        GuitarRecord.Instance.AddRecord(index);
    }

    public void CheckBreakMusic()
    {
        if (!InputController.Instance.BreakMusicButtonDown) return;
        InputController.Instance.BreakMusicButtonDown = false;

        StopPlayAll() ;
    }

    public void CheckBurstMusic()
    {
        for(int i = 0; i < 8; i++)
        {
            if (InputController.Instance.MusicBursts[i])
            {
                InputController.Instance.MusicBursts[i] = false;
                BurstPaticles(i);
            }
        }
    }

    void ResetMusicIndex()
    {
        musicIndex = 0;
    }

    void SetOtoType(EGuitarOtoType type)
    {
        mainAudioSource.clip = guitarEffect.mainClips[(int)type];
        lingerAudioSource.clip = guitarEffect.lingerClips[(int)type];

        StartPlay();
    }

    void StartPlay()
    {
        mainAudioSource.Play();
        lingerAudioSource.Play();
    }

    public void StopPlay()
    {
        lingerAudioSource.Stop();
    }
    public void StopPlayAll ()
    {
        mainAudioSource.Stop();
        lingerAudioSource.Stop();
    }


    public void ExitGuitar(bool playEndAnimation = true)
    {
        if(playEndAnimation)animator.SetTrigger("end"); // 动画事件
        else
        {
            RecoverPlayerSprite();
        }
    }
    public void PlayGuitarAnimation()
    {
        animator.Play("guitar");
    }
    void PlayPlayGuitarAnimation()
    {
        animator.SetTrigger("play");
    }
    bool IsAnimationEnd(string name)
    {
        return animator.GetCurrentAnimatorStateInfo(0).IsName(name) && animator.GetCurrentAnimatorStateInfo(0).normalizedTime >= 0.99f;
    }

    void PlayParticle()
    {
        musicParticles[GetParticleIndex(musicIndex)].Play();
    }
    void BurstPaticles(int index)
    {
        Debug.Log($"------ BurstPaticles: {index} ------");
        ParticleSystem.Particle[] particles = new ParticleSystem.Particle[10];
        musicParticles[index].GetParticles(particles);

        for(int i =0;i<particles.Length;i++)
        {
            positions[i] = particles[i].position;
            if (positions[i] != Vector3.zero)
            {
                MusicBurstPool.Instance.Get(positions[i]);
                burstAudioSource.Play();
            }
        }

        musicParticles[index].Clear();
    }
    int GetParticleIndex(int mIndex)
    {
        int pIndex = 0;
        switch (mIndex)
        {
            case 1: break;
            case 3: pIndex = 1; break;
            case 5: pIndex = 2; break;
            case 6: pIndex = 3; break;
            case 8: pIndex = 4; break;
            case 10: pIndex = 5; break;
            case 12: pIndex = 6; break;
            case 13: pIndex = 7; break;
            default: break;
        }
        return pIndex;
    }


    /* 动画事件 */
    void RecoverPlayerSprite()
    {
        animator.Play("blank");
        PlayerController.Instance.EnableSpriteRenderer();
    }
}
