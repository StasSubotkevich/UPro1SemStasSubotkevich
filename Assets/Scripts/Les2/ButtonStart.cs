using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ButtonStart : MonoBehaviour, IButtonPortal
{
    public void Click()
    {
        GameObject portal = FindObjectOfType<Portal>().gameObject;

        if(portal != null)
            if (portal.transform.GetChild(0).gameObject.activeSelf)
                portal.transform.GetChild(1).gameObject.SetActive(true);
    }
}
