using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class CounterView : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI _textCount;
    [SerializeField] private Counter _counter;

    private void OnEnable()
    {
        _counter.CountChanged += DisplayText;
    }

    private void OnDisable()
    {
        _counter.CountChanged -= DisplayText;
    }

    private void DisplayText(string text)
    {
        _textCount.text = text;
    }
}
