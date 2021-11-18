using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

public class ThrowableKnife : MonoBehaviour
{
	public event Action<ThrowableKnife> OnAppleHit = null;
	public event Action<ThrowableKnife> OnKnifeHit = null;
	public event Action<ThrowableKnife> OnWoodHit = null;

	private Rigidbody2D m_Rigidbody = null;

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
		if (collision.TryGetComponent<WoodBlock>(out var wood))
		{
			m_Rigidbody.velocity = Vector2.zero;
			transform.SetParent(wood.ObstaclesParent);
			gameObject.AddComponent<KnifeObstacle>();
			OnWoodHit?.Invoke(this);
			
			Destroy(this);
		}
		else if (collision.TryGetComponent<AppleObstacle>(out var apple))
		{
			OnAppleHit?.Invoke(this);
			Destroy(apple.gameObject);
		}
		else if (collision.TryGetComponent<KnifeObstacle>(out var knife))
		{
			OnKnifeHit?.Invoke(this);
		}
	}
}
