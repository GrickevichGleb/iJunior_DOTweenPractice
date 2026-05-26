using System;
using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;

public class Scaler : MonoBehaviour
{
    [SerializeField] private float _targetScale = 1.8f;
    [SerializeField] private float _duration = 2f;
    private void Start()
    {
        transform.DOScale(new Vector3(_targetScale, _targetScale, _targetScale), _duration)
            .SetEase(Ease.Linear)
            .SetLoops(-1, LoopType.Yoyo);
    }
}
