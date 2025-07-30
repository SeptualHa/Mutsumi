using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "InteractableSO", menuName = "Mutsumi/InteractableSO")]
public class InteractableSO : ScriptableObject
{
    [Serializable]
    public class InteractableType
    {
        public e_InteractableType type;
        public string text;
    }

    public List<InteractableType> interactableTypes;

    public Material normalMaterial;
    public Material highlightMaterial;

    public string this[e_InteractableType type]
    {
        get
        {
            foreach (var interactable in interactableTypes)
            {
                if (interactable.type == type)
                {
                    return interactable.text;
                }
            }
            return string.Empty;
        }
    }
}
