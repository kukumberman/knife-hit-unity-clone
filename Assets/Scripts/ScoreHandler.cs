using System.Collections;
using System.Collections.Generic;
using System;
using UnityEngine;

public class ScoreHandler : MonoBehaviour
{
    public Action<int> OnScoreChanged = null;
	public Action<int> OnMaxScoreChanged = null;
	public Action<int> OnLevelScoreChanged = null;

	private SaveManager m_SaveManager = null;
	//private GameplayManager m_GameplayManager = null;

	private SaveData m_SaveData = null;

	private int m_CurrentScore = 0;

	private void Awake()
	{
		m_SaveManager = FindObjectOfType<SaveManager>();
		//m_GameplayManager = FindObjectOfType<GameplayManager>();
	}

	private void OnEnable()
	{
		m_SaveManager.OnSaveLoaded += M_SaveManager_OnSaveLoaded;
		//m_GameplayManager.OnLevelStarted += M_GameplayManager_OnLevelStarted;
	}

	private void OnDisable()
	{
		m_SaveManager.OnSaveLoaded -= M_SaveManager_OnSaveLoaded;
		//m_GameplayManager.OnLevelStarted -= M_GameplayManager_OnLevelStarted;
	}

	private void M_SaveManager_OnSaveLoaded(SaveData data)
	{
		m_SaveData = data;

		OnMaxScoreChanged?.Invoke(m_SaveData.MaxScore);

		OnLevelScoreChanged?.Invoke(m_SaveData.MaxLevelReached);

		SyncCurrentScore();
	}

	private void M_GameplayManager_OnLevelStarted(GameplayManager.OnLevelStartedEventArgs args)
	{
		if (args.LevelIndex > m_SaveData.MaxLevelReached)
		{
			m_SaveData.MaxLevelReached = args.LevelIndex;
			m_SaveManager.Save();
		}
	}

	public void AddScore(int value)
	{
		m_CurrentScore += value;

		if (m_CurrentScore > m_SaveData.MaxScore)
		{
			m_SaveData.MaxScore = m_CurrentScore;
			m_SaveManager.Save();
		}

		SyncCurrentScore();
	}



	private void SyncCurrentScore()
	{
		OnScoreChanged?.Invoke(m_CurrentScore);
	}
}
