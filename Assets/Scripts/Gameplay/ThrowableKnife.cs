using System.Collections;
using System.Collections.Generic;
using System;
using UnityEngine;
using DG.Tweening;

public class ThrowableKnife : MonoBehaviour
{
	public event Action<ThrowableKnife> OnAppleHit = null;
	public event Action<ThrowableKnife> OnKnifeHit = null;
	public event Action<ThrowableKnife> OnWoodHit = null;

	private Rigidbody2D m_Rigidbody = null;

	private bool isBullshit = false;

	private void Awake()
	{
		m_Rigidbody = gameObject.AddComponent<Rigidbody2D>();
		m_Rigidbody.gravityScale = 0;
	}

	public void Move(float speed)
	{
		m_Rigidbody.velocity = Vector2.up * speed;
	}

	private void OnTriggerEnter2D(Collider2D collision)
	{
		if (collision.TryGetComponent<KnifeObstacle>(out var knife))
		{
			OnKnifeHit?.Invoke(this);
			PlayAnimation();
			isBullshit = true;
		}
		else if (collision.TryGetComponent<WoodBlock>(out var wood))
		{
			//m_Rigidbody.velocity = Vector2.zero;
			Destroy(m_Rigidbody);

			if (isBullshit)
			{
				Debug.Log("bullshit");
				return;
			}

			transform.SetParent(wood.ObstaclesParent);
			gameObject.AddComponent<KnifeObstacle>();
			OnWoodHit?.Invoke(this);
			
			Destroy(this);
		}
		else if (collision.TryGetComponent<AppleObstacle>(out var apple))
		{
			OnAppleHit?.Invoke(this);
			apple.Animate();
		}
	}

	private void PlayAnimation()
	{
		// bullshit error, better to spawn separate particle object

		Vector3 pos = transform.position;
		Vector3 target = pos - Vector3.up * 5;

		transform.DORotate(Vector3.forward * 360 * 2, 1, RotateMode.WorldAxisAdd);

		transform.DOMove(target, 1).OnComplete(() =>
		{
			Destroy(gameObject);
		});
	}
}
