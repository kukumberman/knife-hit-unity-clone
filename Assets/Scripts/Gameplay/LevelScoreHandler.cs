using System.Collections;
using System.Collections.Generic;
using System;
using UnityEngine;

public class LevelScoreHandler : MonoBehaviour
{
	public Action<int> OnLevelScoreChanged = null;

	private GameplayManager m_GameplayManager = null;
	private SaveManager m_SaveManager = null;
	private SaveData m_SaveData = null;

	private void Awake()
	{
		m_SaveManager = FindObjectOfType<SaveManager>();
		m_GameplayManager = FindObjectOfType<GameplayManager>();
	}

	private void OnEnable()
	{
		m_SaveManager.OnSaveLoaded += M_SaveManager_OnSaveLoaded;
		m_GameplayManager.OnLevelStarted += M_GameplayManager_OnLevelStarted;
	}

	private void OnDisable()
	{
		m_SaveManager.OnSaveLoaded -= M_SaveManager_OnSaveLoaded;
		m_GameplayManager.OnLevelStarted -= M_GameplayManager_OnLevelStarted;
	}

	private void M_SaveManager_OnSaveLoaded(SaveData data)
	{
		m_SaveData = data;

		OnLevelScoreChanged?.Invoke(m_SaveData.MaxLevelReached);
	}

	private void M_GameplayManager_OnLevelStarted(GameplayManager.OnLevelStartedEventArgs args)
	{
		if (args.LevelIndex == 0) return;

		if (args.LevelIndex > m_SaveData.MaxLevelReached)
		{
			m_SaveData.MaxLevelReached = args.LevelIndex;
			m_SaveManager.Save();
		}
	}
}
