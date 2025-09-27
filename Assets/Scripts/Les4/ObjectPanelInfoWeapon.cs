using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ObjectPanelInfoWeapon : ObjectPanelInfo
{
    [SerializeField]
    private Button _button;
    private void Start()
    {
        _button.onClick.AddListener(() =>
        {
            Debug.Log("Level up");
        });
    }
}
