using System;
using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class TextChanger : MonoBehaviour
{
    [SerializeField] private string _replaceText = "Another text";
    [SerializeField] private string _additionalText = " with some addition";
    [SerializeField] private string _enumerationReplace = "Completely different text";

    [SerializeField] private Text _text;
    [SerializeField] private float _duration = 2f;
    [SerializeField] private float _delay = 1f;
    
    private Sequence _sequence;

    private void Start()
    {
        _sequence = DOTween.Sequence();

        _sequence.Append(_text.DOText(_replaceText, _duration).SetDelay(_delay));
        _sequence.Append(_text.DOText(_additionalText, _duration).SetRelative().SetDelay(_delay));
        _sequence.Append(_text.DOText(_enumerationReplace, _duration, scrambleMode: ScrambleMode.Numerals).SetDelay(_delay));

        _sequence.Play();
    }
}
