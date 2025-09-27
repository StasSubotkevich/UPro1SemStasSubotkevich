using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;

public class AnimationButton : MonoBehaviour
{
    private void Start()
    {
        Anim();
    }
    private void Anim()
    {
        Sequence seq = DOTween.Sequence();

        seq.Append(transform.DOScale(new Vector3(1.2f, 1.2f, 1.2f), 1f));
        seq.Append(transform.DOScale(new Vector3(1f, 1f, 1f), 1f));

        seq.SetLoops(-1);
    }
}
