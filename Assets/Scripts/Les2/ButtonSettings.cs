using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ButtonSettings : MonoBehaviour, IButtonPortal
{
    public void Click()
    {
        FindObjectOfType<Portal>()?.transform.GetChild(0).gameObject.SetActive(true);
    }
}
