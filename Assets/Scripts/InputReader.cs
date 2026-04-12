using System;
using UnityEngine;

public class InputReader : MonoBehaviour
{
    public event Action MouseClicked;

    private void Update()
    {
        if (Input.GetMouseButtonUp(0))
        {
            MouseClicked?.Invoke();
        }
    }
}
