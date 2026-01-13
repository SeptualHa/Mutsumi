using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class HardGuidePanelController : MonoBehaviour
{
    public static HardGuidePanelController Instance;

    public TMP_Text txt_title;
    public TMP_Text txt_brief;
    public Image img;

    private void Awake()
    {
        Instance = this;

        gameObject.SetActive(false);
    }

    private void OnEnable()
    {
        if (!InputController.Instance) return;

        /* 禁用角色输入 */
        InputController.Instance.SwitchUIInput();

        /* 输入事件*/
        AddInputEvents();

        Time.timeScale = 0;
    }

    private void OnDisable()
    {
        if (!InputController.Instance) return;

        /* 启用角色输入 */
        InputController.Instance.SwitchCharInput();

        /* 输入事件*/
        RemoveInputEvents();

        Time.timeScale = 1;
    }

    void AddInputEvents()
    {
        if (!InputController.Instance) return;
        InputController.Instance.AddEscapeAction(UIConfirm);
    }
    void RemoveInputEvents()
    {
        if (!InputController.Instance) return;
        InputController.Instance.AddEscapeAction(UIConfirm, false);
    }

    #region input事件

    void UIConfirm(UnityEngine.InputSystem.InputAction.CallbackContext obj)
    {
        gameObject.SetActive(false);
    }

    #endregion

    public void ShowHardGuide(int id)
    {
        cfg.mtm.HardGuide guide = TableManager.tables.TbHardGuide.Get(id);

        txt_title.text = guide.Title;
        txt_brief.text = guide.Brief.Replace("\\n", "\n"); ;
        img.sprite = Resources.Load<Sprite>("Art/Guide/" + guide.Image);
        img.SetNativeSize();

        gameObject.SetActive(true);
    }

}
