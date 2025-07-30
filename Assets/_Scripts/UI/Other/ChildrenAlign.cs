using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ChildrenAlign : MonoBehaviour
{
    public RectTransform[] Children;
    [SerializeField] private int showingCount = 3;
    [SerializeField] private float width;


    public void UpdateChildrenAlign(int count)
    {
        width = GetComponent<RectTransform>().rect.width;
        showingCount = count;


        for (int i = 0; i < Children.Length; i++)
        {
            if (Children[i] != null)
            {
                if (i < showingCount)
                {
                    Children[i].gameObject.SetActive(true);
                    float position = width / (showingCount - 1) * i;
                    Children[i].anchoredPosition = Vector2.right * position;
                }
                else Children[i].gameObject.SetActive(false);
            }
        }

    }
}
