using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ScoreLabel : MonoBehaviour
{
	[SerializeField] private Text m_Label = null;

	private ScoreHandler m_ScoreHandler = null;

	private void Awake()
	{
		m_ScoreHandler = FindObjectOfType<ScoreHandler>();
	}

	private void OnEnable()
	{
		m_ScoreHandler.OnScoreChanged += M_Wallet_OnScoreChanged;
	}

	private void OnDisable()
	{
		m_ScoreHandler.OnScoreChanged -= M_Wallet_OnScoreChanged;
	}

	private void M_Wallet_OnScoreChanged(int value)
	{
		m_Label.text = $"{value}";
	}
}
