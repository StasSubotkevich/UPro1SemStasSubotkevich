using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public interface ITool
{
    void Use();
    void Take(Vector3 pos, Transform parent);
    void Throw();
}
