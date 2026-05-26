using System;
using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;

public class ColorChanger : MonoBehaviour
{
    [SerializeField] private Color _targetColor = Color.green;
    [SerializeField] private float _duration = 2f;
    
    private MeshRenderer _meshRenderer;
    private Color _startColor;

    private void Awake()
    {
        _meshRenderer = GetComponent<MeshRenderer>();
        _startColor = _meshRenderer.material.color;
    }

    private void Start()
    {
        _meshRenderer.material.DOColor(_targetColor, _duration)
            .SetEase(Ease.Linear)
            .SetLoops(-1, LoopType.Yoyo);
    }
}
