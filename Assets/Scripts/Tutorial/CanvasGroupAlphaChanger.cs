using System.Collections.Generic;
using System;
using System.Collections;
using UnityEngine;
using System.Linq;

public class CanvasGroupAlphaChanger : MonoBehaviour
{
    [SerializeField] private float timeToAppear = 0.5f;
    [SerializeField] private float timeToDisappear = 1.5f;

    private static List<CanvasGroup> objectsMadeVisible = new();

    protected void MakeVisible(CanvasGroup obj, float delay = 0)
    {
        StartCoroutine(MakeVisibleCoroutine(obj, delay));
    }

    protected void MakeInvisible(CanvasGroup obj, float delay = 0)
    {
        StartCoroutine(MakeInvisibleCoroutine(obj, delay));
    }

    private IEnumerator MakeVisibleCoroutine(CanvasGroup obj, float delay)
    {
        yield return new WaitForSeconds(delay);

        if (!objectsMadeVisible.Contains(obj))
            objectsMadeVisible.Add(obj);

        float passedTime = obj.alpha * timeToAppear;

        bool canceled = false;
        while (passedTime <= timeToAppear)
        {
            yield return null;
            if (!objectsMadeVisible.Contains(obj))
            {
                canceled = true;
                break;
            }

            passedTime += Time.unscaledDeltaTime;
            obj.alpha = Mathf.Clamp01(passedTime / timeToAppear);
        }

        if (!canceled)
            obj.alpha = 1;
    }

    private IEnumerator MakeInvisibleCoroutine(CanvasGroup obj, float delay)
    {
        yield return new WaitForSeconds(delay);

        if (objectsMadeVisible.Contains(obj))
            objectsMadeVisible.Remove(obj);

        float passedTime = (1 - obj.alpha) * timeToDisappear;

        bool canceled = false;
        while (passedTime <= timeToDisappear)
        {
            yield return null;
            if (objectsMadeVisible.Contains(obj))
            {
                canceled = true;
                Debug.Log("Hello");
                break;
            }

            passedTime += Time.unscaledDeltaTime;
            obj.alpha = 1 - Mathf.Clamp01(passedTime / timeToAppear);
        }

        if (!canceled)
            obj.alpha = 0;
    }
}
