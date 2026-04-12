using System;
using System.Collections;
using TMPro;
using UnityEngine;

public class Counter : MonoBehaviour
{
    [SerializeField] private float _timeStep;
    [SerializeField] private InputReader _inputReader;

    private int _currentCount;
    private bool _isCounting = false;
    private WaitForSeconds _wait;
    private Coroutine _coroutine;
    public event Action <string> CountChanged;

    private void Start()
    {
        _wait = new WaitForSeconds(_timeStep);
    }

    private void OnEnable()
    {
        _inputReader.MouseClicked += StartProgram;
    }

    private void OnDisable()
    {
        _inputReader.MouseClicked -= StartProgram;
    }


    private void StartProgram()
    {
        if (_isCounting == false)
        {
            _isCounting = true;
            _coroutine = StartCoroutine(CountNumber());
        }
        else
        {
            _isCounting = false;
            StopCoroutine(_coroutine);
        }
    }  

    private IEnumerator CountNumber()
    {
        while (_isCounting)
        {
            yield return _wait;
            _currentCount++;
            CountChanged?.Invoke(_currentCount.ToString());
        }
    } 
}
