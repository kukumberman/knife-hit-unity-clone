using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class StageCounterLabel : MonoBehaviour
{
    [SerializeField] private Text m_Label = null;
	[SerializeField] private string m_DisplayFormat = "Уровень {0}";

	private GameplayManager m_GameplayManager = null;

	private void Awake()
	{
		m_GameplayManager = FindObjectOfType<GameplayManager>();
	}

	private void OnEnable()
	{
		m_GameplayManager.OnLevelStarted += M_GameplayManager_OnLevelStarted;
	}

	private void OnDisable()
	{
		m_GameplayManager.OnLevelStarted -= M_GameplayManager_OnLevelStarted;
	}

	private void M_GameplayManager_OnLevelStarted(GameplayManager.OnLevelStartedEventArgs args)
	{
		m_Label.text = string.Format(m_DisplayFormat, args.LevelIndex + 1);
	}
}
