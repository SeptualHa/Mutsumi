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
    [SerializeField] private int musicIndex;
    [SerializeField] private Vector2 tuneDirection;
    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(this);

        animator = GetComponent<Animator>();

        ResetMusicIndex();
    }

    public void CheckPlayOto()
    {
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
    }

    public void CheckBreakMusic()
    {
        if (!InputController.Instance.BreakMusicButtonDown) return;
        InputController.Instance.BreakMusicButtonDown = false;

        StopPlayAll() ;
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
    public void SetOtoType(AudioClip main, AudioClip linger)
    {
        mainAudioSource.clip = main;
        lingerAudioSource.clip = linger;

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


    public void ExitGuitar()
    {
        animator.SetTrigger("end"); // 动画事件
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


    /* 动画事件 */
    void RecoverPlayerSprite()
    {
        animator.Play("blank");
        PlayerController.Instance.EnableSpriteRenderer();
    }
}
