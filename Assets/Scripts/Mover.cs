using System;
using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;

public class Mover : MonoBehaviour
{
    [SerializeField] private float _amplitude = 3f;

    private Vector3 _targetPosition;
    private void Start()
    {
        _targetPosition = transform.position + Vector3.forward * _amplitude;

        transform.DOMove(_targetPosition, 2f).SetEase(Ease.Linear).SetLoops(-1, LoopType.Yoyo);
    }
}
