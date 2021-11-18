using System.Collections;
using System.Collections.Generic;
using System;
using UnityEngine;

public class ScoreHandler : MonoBehaviour
{
    public Action<int> OnScoreChanged = null;

	public Action<int> OnMaxScoreChanged = null;

	private SaveManager m_SaveManager = null;

	private SaveData m_SaveData = null;

	private int m_CurrentScore = 0;

	private void Awake()
	{
		m_SaveManager = FindObjectOfType<SaveManager>();
	}

	private void OnEnable()
	{
		m_SaveManager.OnSaveLoaded += M_SaveManager_OnSaveLoaded;
	}
	
	private void OnDisable()
	{
		m_SaveManager.OnSaveLoaded -= M_SaveManager_OnSaveLoaded;
	}

	private void M_SaveManager_OnSaveLoaded(SaveData data)
	{
		m_SaveData = data;

		Sync();
	}

	public void AddScore(int value)
	{
		m_CurrentScore += value;

		if (m_CurrentScore > m_SaveData.MaxScore)
		{
			m_SaveData.MaxScore = m_CurrentScore;
			m_SaveManager.Save();
		}

		Sync();
	}

	private void Sync()
	{
		OnScoreChanged?.Invoke(m_CurrentScore);
	}
}
