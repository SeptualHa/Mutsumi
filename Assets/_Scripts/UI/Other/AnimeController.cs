using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AnimeController : MonoBehaviour
{
    void AnimeEnd()
    {
        ChatController.Instance.EndAnime();
        Destroy(gameObject);
    }
}
