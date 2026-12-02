using System;
using System.Collections;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Events;

/// <summary>
/// Invokes a unity event after start
/// </summary>
namespace CSC
{
    public class AfterStartAction : MonoBehaviour
    {
        [SerializeField] private UnityEvent OnStart;
        [SerializeField] private int DelayedFrames;

        private void Start()
        {
            StartCoroutine(InvokeCoroutine());
        }

        private IEnumerator InvokeCoroutine()
        {
            for(int i = 0; i < DelayedFrames; i++)
            {
                yield return null;
            }

            OnStart.Invoke();
        }
    }

}