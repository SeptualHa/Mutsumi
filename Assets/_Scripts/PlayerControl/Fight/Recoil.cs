using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Recoil : MonoBehaviour
{
    [SerializeField] private float recoilForce;
    [SerializeField] private Vector2 recoilDirection;
    [SerializeField] private float recoilGravity = 999;
    [SerializeField] private float recoilDuration = 0;
    [SerializeField] private bool recoilAir = false;
    [SerializeField] private bool recoilGround = false;
    [SerializeField] private bool resetCanJumpAir;
    [SerializeField] private bool resetCanRush;
    //[SerializeField] private Rigidbody2D rb;
    [SerializeField] private bool recoiled;

    private void OnEnable()
    {
        recoiled = false;
    }

    public void AddRecoilForceToObj(Collider2D col)
    {
        if (recoiled) return;
        if (!col.GetComponent<ProvideRecoil>() && !col.GetComponent<Hit>()) return;

        if (PlayerController.Instance.IsOnGround())
        {
            if (!recoilGround) return;
        }
        else if (!recoilAir) return;

        recoiled = true;
        PlayerController.Instance.SetCanNotMove(recoilDirection * recoilForce, recoilGravity, recoilDuration);
        if (resetCanJumpAir) PlayerController.Instance.ResetCanJumpAir();
        if (resetCanRush) PlayerController.Instance.ResetCanRush();
        Debug.Log($"Add Recoil Force");
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        //Debug.Log($"Recoil > OnTriggerEnter2D");
        AddRecoilForceToObj(collision);
    }
}
