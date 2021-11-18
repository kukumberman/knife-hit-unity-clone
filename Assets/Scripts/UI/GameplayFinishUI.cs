using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameplayFinishUI : MonoBehaviour
{
	[SerializeField] private GameObject m_Content = null;
	
	private GameplayManager m_GameplayManager = null;

	private void Awake()
	{
		m_GameplayManager = FindObjectOfType<GameplayManager>();
	}

	private void Start()
	{
		m_Content.SetActive(false);
	}

	private void OnEnable()
	{
		m_GameplayManager.OnGameFailure += M_GameplayManager_OnGameFailure;
	}

	private void OnDisable()
	{
		m_GameplayManager.OnGameFailure -= M_GameplayManager_OnGameFailure;
	}

	private void M_GameplayManager_OnGameFailure()
	{
		m_Content.SetActive(true);
	}
}
