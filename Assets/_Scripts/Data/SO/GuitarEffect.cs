using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum EGuitarOtoType
{
    si_0,
    do_1, reb_1, re_1, mib_1, mi_1, fa_1, sob_1, so_1, lab_1, la_1, sib_1, si_1,
    do_2, reb_2, re_2, mib_2, mi_2, fa_2, sob_2, so_2, lab_2, la_2, sib_2, si_2,
    do_3, reb_3, re_3, mib_3, mi_3, fa_3, sob_3, so_3, lab_3, la_3, sib_3, si_3,
    do_4, reb_4
}

[CreateAssetMenu(fileName = "GuitarEff_", menuName = "Mutsumi/GuitarAudios")]
public class GuitarEffect : ScriptableObject
{
    public AudioClip[] mainClips = new AudioClip[39];
    public AudioClip[] lingerClips = new AudioClip[39];
}
