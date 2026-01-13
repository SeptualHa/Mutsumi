using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MaterialController : MonoBehaviour
{
    private Material originMat;
    [SerializeField] private SpriteRenderer[] sprites;

    private void Awake()
    {
        sprites = GetComponentsInChildren<SpriteRenderer>();
        originMat = sprites[0].material;
    }

    public void SetMaterial(Material mat)
    {
        foreach (var sprite in sprites)
        {
            sprite.material = mat;
        }
    }
    public void ResetMaterial()
    {
        foreach (var sprite in sprites)
        {
            if(sprite != null)sprite.material = originMat;
        }
    }

}
