using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

public class HideSwitch : StateSwitch
{
    [Header("0：未解锁")]
    [Header("1：已解锁")]
    public GameObject hide_obj;
    public Collider2D[] cols;
    public SpriteRenderer[] spriteRenderers;
    public Tilemap[] hide_tilemaps;
    [Space]
    public GameObject unhide_obj;
    public Tilemap[] unhide_tilemaps;

    [SerializeField] private float fade_out_speed = 1f;

    //public Animator animator;

    private void Awake()
    {
        state_count = 2;

        //animator = GetComponent<Animator>();
    }

    private void OnEnable()
    {
        /* 测试用，后面删 */
        SetInitialState(0);
    }

    public void SetInitialState(int state)
    {
        currentState = state;

        switch (currentState)
        {
            case 1:
                Unhide();
                break;
            default: break;
        }
    }

    public override void SwitchState(int index)
    {
        base.SwitchState(index);

        switch (currentState)
        {
            case 1:
                UnlockArea();
                break;
            default: break;
        }
    }



    void UnlockArea()
    {
        foreach (var col in cols)
        {
            col.enabled = false;
        }

        if (unhide_obj) unhide_obj.SetActive(true);

        StartCoroutine(IEFadeOut());
    }
    void Unhide()
    {
        hide_obj.SetActive(false);
    }

    IEnumerator IEFadeOut()
    {
        Color color;
        float a = 1;
        while (true)
        {
            a -= fade_out_speed * Time.deltaTime;

            if (a <= 0)
            {
                /* 完全消失 */
                Unhide();
                break;
            }

            foreach (var sprite in spriteRenderers)
            {
                color = sprite.color;
                sprite.color = new Color(color.r, color.g, color.b, a);
            }
            foreach (var tilemap in hide_tilemaps)
            {
                color = tilemap.color;
                tilemap.color = new Color(color.r, color.g, color.b, a);
            }

            foreach (var tilemap in unhide_tilemaps)
            {
                color = tilemap.color;
                tilemap.color = new Color(color.r, color.g, color.b, 1 - a);
            }
            yield return null;
        }
    }
}
