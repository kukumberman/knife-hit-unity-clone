using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class KnifeCounter : MonoBehaviour
{
	[SerializeField] private KnifeIcon m_IconPrefab = null;
	[SerializeField] private Transform m_IconsParent = null;

    private GameplayManager m_GameplayManager = null;

	private KnifeIcon[] m_KnifeIcons = null;

	private void Awake()
	{
        m_GameplayManager = FindObjectOfType<GameplayManager>();
	}

	private void OnEnable()
	{
		m_GameplayManager.OnKnifeCountChanged += M_GameplayManager_OnKnifeCountChanged;
		m_GameplayManager.OnLevelStarted += M_GameplayManager_OnLevelStarted;
	}

	private void OnDisable()
	{
		m_GameplayManager.OnKnifeCountChanged -= M_GameplayManager_OnKnifeCountChanged;
		m_GameplayManager.OnLevelStarted -= M_GameplayManager_OnLevelStarted;
	}

	private void M_GameplayManager_OnLevelStarted(GameplayManager.OnLevelStartedEventArgs args)
	{
		m_IconsParent.DestoryChilds();
		SpawnIcons(args.Level.KnifeCount);
	}

	private void M_GameplayManager_OnKnifeCountChanged(GameplayManager.OnKnifeCountChangedEventArgs args)
	{
		UpdateIcons(args.CurrentAmount);
	}

	private void SpawnIcons(int max)
	{
		m_KnifeIcons = new KnifeIcon[max];

		for (int i = 0; i < max; i++)
		{
			KnifeIcon icon = Instantiate(m_IconPrefab, m_IconsParent);
			m_KnifeIcons[i] = icon;
		}
	}

	private void UpdateIcons(int current)
	{
		for (int i = 0; i < m_KnifeIcons.Length; i++)
		{
			bool active = i < current;
			m_KnifeIcons[i].UpdateVisual(active);
		}
	}
}
