using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ScreenController : MonoBehaviour
{
    public static ScreenController Instance;

    [Header("Canvas")]
    [SerializeField] private CanvasGroup canvasGroup;

    [Space(5)]
    [Header("Silhouette")]
    [SerializeField] private Material dyingMat;
    [SerializeField] private Material deadMat;
    [SerializeField] private Material killMat;
    private List<MaterialController> materialControllers = new List<MaterialController>();

    private void Awake()
    {
        Instance = this;
    }

    void HideUI()
    {
        canvasGroup.alpha = 0;
    }
    void ShowUI()
    {
        canvasGroup.alpha = 1;
    }

    void SetSilhouette(Material material)
    {
        PlayerController.Instance.GetComponent<MaterialController>().SetMaterial(material);

        materialControllers.Clear();

        Vector2 lb = Camera.main.ViewportToWorldPoint(Vector3.zero);
        Vector2 rt = Camera.main.ViewportToWorldPoint(Vector3.one);

        Collider2D[] cols = Physics2D.OverlapBoxAll(transform.position, rt - lb, 0, 1 << 19);

        foreach (var col in cols)
        {
            //Debug.Log($"col.name = {col.name}");
            MaterialController mc = col.GetComponent<MaterialController>();
            if (mc != null)
            {
                //Debug.Log($"{col.name} has a mc");
                materialControllers.Add(mc);
                mc.SetMaterial(material);
            }
        }
    }
    void ResetSilhouette()
    {
        PlayerController.Instance.GetComponent<MaterialController>().ResetMaterial();

        foreach (var mc in materialControllers)
        {
            mc.ResetMaterial();
        }
    }

    public void PlayDyingEffect()
    {
        ThisScene.Instance.SetLight();
        HideUI();
        SetSilhouette(dyingMat);
    }
    public void PlayDeadEffect()
    {
        ThisScene.Instance.SetLight();
        HideUI();
        SetSilhouette(deadMat);
    }
    public void PlayKillEffect()
    {
        ThisScene.Instance.SetLight();
        HideUI();
        SetSilhouette(killMat);
    }
    public void EndSilhoutteEffect()
    {
        ThisScene.Instance.ResetLight();
        ShowUI();
        ResetSilhouette();
    }
}
