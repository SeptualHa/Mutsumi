using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AnimePanelController : MonoBehaviour
{
    public static AnimePanelController Instance;

    //private bool isPLaying;
    private AnimeController currentAnime;

    private void Awake()
    {
        Instance = this;
    }

    public void PlayAnime(string name)
    {
        currentAnime = Resources.Load<AnimeController>("Prefeb/Anime/Anime_" + name);
        Instantiate(currentAnime,transform);
        //isPLaying = true;
    }
}
