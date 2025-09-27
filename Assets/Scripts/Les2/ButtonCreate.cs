using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ButtonCreate : MonoBehaviour, IButtonPortal
{
    [SerializeField]
    private GameObject prefabPortal;
    public void Click()
    {
        Instantiate(prefabPortal);
    }
}
