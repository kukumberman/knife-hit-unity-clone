using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ThrowableKnife : MonoBehaviour
{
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
			transform.SetParent(wood.transform);
			gameObject.AddComponent<KnifeObstacle>();
			Destroy(this);
		}
		
		if (collision.TryGetComponent<AppleObstacle>(out var apple))
		{
			Destroy(apple.gameObject);
		}
		
		if (collision.TryGetComponent<KnifeObstacle>(out var knife))
		{
			Destroy(knife.gameObject);
		}
	}
}
