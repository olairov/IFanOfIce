using System.Collections.Generic;
using System;
using System.Collections;
using UnityEngine;
using System.Linq;
using Unity.VisualScripting;

public class CanvasGroupAlphaChanger : MonoBehaviour
{
    [Header("Default Appearing Times")]
    [SerializeField] private float defaultTimeToAppear = 0.5f;
    [SerializeField] private float defaultTimeToDisappear = 1.5f;

    private static List<CanvasGroup> objectsMadeVisible = new();

    protected void MakeVisible(CanvasGroup obj, float delay = 0, float timeToAppear = -1)
    {
        StartCoroutine(MakeVisibleCoroutine(obj, delay, timeToAppear));
    }

    protected void MakeInvisible(CanvasGroup obj, float delay = 0, float timeToDisappear = -1)
    {
        StartCoroutine(MakeInvisibleCoroutine(obj, delay, timeToDisappear));
    }

    private IEnumerator MakeVisibleCoroutine(CanvasGroup obj, float delay, float timeToAppear)
    {
        if (timeToAppear < 0)
            timeToAppear = defaultTimeToAppear;

        yield return new WaitForSecondsRealtime(delay);

        if (!objectsMadeVisible.Contains(obj))
            objectsMadeVisible.Add(obj);
        else
            yield break;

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

    private IEnumerator MakeInvisibleCoroutine(CanvasGroup obj, float delay, float timeToDisappear)
    {
        if (timeToDisappear < 0)
            timeToDisappear = defaultTimeToDisappear;

        yield return new WaitForSecondsRealtime(delay);

        if (objectsMadeVisible.Contains(obj))
            objectsMadeVisible.Remove(obj);
        else
            yield break;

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
            obj.alpha = 1 - Mathf.Clamp01(passedTime / timeToDisappear);
        }

        if (!canceled)
            obj.alpha = 0;
    }
}
