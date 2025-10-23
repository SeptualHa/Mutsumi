using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Recoil : MonoBehaviour
{
    [SerializeField] private float recoilForce;
    [SerializeField] private Vector2 recoilDirection;
    //[SerializeField] private Rigidbody2D rb;
    [SerializeField] private bool recoiled;

    private void OnEnable()
    {
        recoiled = false;
    }

    public void AddRecoilForceToObj(Collider2D col)
    {
        if (recoiled) return;
        if (!col.GetComponent<ProvideRecoil>()) return;

        recoiled = true;
        PlayerController.Instance.SetCanNotMove(recoilDirection * recoilForce);
        PlayerController.Instance.ResetCanJumpAir();
        PlayerController.Instance.ResetCanRush();
        Debug.Log($"Add Recoil Force");
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        Debug.Log($"Recoil > OnTriggerEnter2D");
        AddRecoilForceToObj(collision);
    }
}
