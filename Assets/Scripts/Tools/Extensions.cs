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
}
