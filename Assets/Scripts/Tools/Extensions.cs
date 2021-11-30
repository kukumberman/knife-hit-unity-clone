using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

public static class Extensions
{
    public static void DestoryChilds(this Transform transform)
	{
		foreach (Transform child in transform)
		{
			UnityEngine.Object.Destroy(child.gameObject);
		}
	}

	public static void InvokeDelayed(this MonoBehaviour mono, float delay, Action action)
	{
		mono.StartCoroutine(InvokeDelayedRoutine(delay, action));
	}

	private static IEnumerator InvokeDelayedRoutine(float delay, Action action)
	{
		yield return new WaitForSeconds(delay);
		action();
	}

	public static float Remap(this float input, float oldLow, float oldHigh, float newLow, float newHigh)
	{
		float t = Mathf.InverseLerp(oldLow, oldHigh, input);
		return Mathf.Lerp(newLow, newHigh, t);
	}

	public static T[] Shuffle<T>(T[] array)
	{
		for (int i = array.Length - 1; i > 0; i--)
		{
			int j = UnityEngine.Random.Range(0, i + 1);
			(array[i], array[j]) = (array[j], array[i]);
		}
		return array;
	}
}
