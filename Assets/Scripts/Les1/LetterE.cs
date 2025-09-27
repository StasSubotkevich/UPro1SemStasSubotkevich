using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LetterE : MonoBehaviour, ILetter
{

    public void MouseHovered()
    {
        Sequence sequence = DOTween.Sequence();

        sequence.Append(transform.DOShakeRotation(1, 5, 5, 70));
        sequence.Join(transform.DOScale(new Vector3(25f, 25f, 25f), 1));
        sequence.AppendInterval(1);
        sequence.Append(transform.DOScale(new Vector3(100f, 100f, 100f), 1));

        sequence.Play();
    }
}


