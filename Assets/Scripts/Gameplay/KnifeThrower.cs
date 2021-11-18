using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

public class KnifeThrower : MonoBehaviour
{
	public event Action<ThrowableKnife> OnKnifeSpawned = null;

	[SerializeField] private float m_KnifeSpeed = 20;
    [SerializeField] private ThrowableKnife m_KnifePrefab = null;
    [SerializeField] private Transform m_SpawnPoint = null;

    private ThrowableKnife m_Knife = null;

	public void Throw()
	{
		m_Knife.Move(m_KnifeSpeed);
	}

	public void CreateKnife()
	{
		m_Knife = Instantiate(m_KnifePrefab, m_SpawnPoint.position, Quaternion.identity);

		OnKnifeSpawned?.Invoke(m_Knife);
	}
}
