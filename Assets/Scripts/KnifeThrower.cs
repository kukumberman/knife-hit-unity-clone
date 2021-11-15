using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class KnifeThrower : MonoBehaviour
{
	[SerializeField] private float m_KnifeSpeed = 20;
    [SerializeField] private ThrowableKnife m_KnifePrefab = null;
    [SerializeField] private Transform m_SpawnPoint = null;

    private ThrowableKnife m_Knife = null;

	private void Start()
	{
		CreateKnife();
	}

	public void Throw()
	{
		m_Knife.Move(m_KnifeSpeed);
		CreateKnife();
	}

	private void CreateKnife()
	{
		m_Knife = Instantiate(m_KnifePrefab, m_SpawnPoint.position, Quaternion.identity);
	}
}
