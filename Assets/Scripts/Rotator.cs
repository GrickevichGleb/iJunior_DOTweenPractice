using System;
using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;

public class Rotator : MonoBehaviour
{
    [SerializeField] private float _rotDegree = 90f;
    [SerializeField] private float _duration = 1f;
    
    private void Start()
    {
        transform.DORotate(new Vector3(0f, _rotDegree, 0f), _duration)
            .SetEase(Ease.Linear)
            .SetLoops(-1, LoopType.Incremental);
    }
}
