using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StageVisual : MonoBehaviour
{
    [SerializeField] private StageIcon m_StageIconPrefab = null;
    [SerializeField] private Transform m_IconsParent = null;

	public int count = 5;
	public int index = 0;

	private GameplayManager m_GameplayManager = null;

	private StageIcon[] m_Icons = null;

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
		SpawnIcons();
		UpdateIcons();
	}

	private void SpawnIcons()
	{
		m_IconsParent.DestoryChilds();

		m_Icons = new StageIcon[count];

		for (int i = 0; i < m_Icons.Length; i++)
		{
			m_Icons[i] = Instantiate(m_StageIconPrefab, m_IconsParent);
		}
	}

	[ContextMenu("upd icons")]
	private void UpdateIcons()
	{
		for (int i = 0; i < m_Icons.Length; i++)
		{
			bool isBoss = i == m_Icons.Length - 1;
			bool isActive = i <= index;

			StageIcon icon = m_Icons[i];
			icon.UpdateSprite(isBoss);
			icon.UpdateColor(isActive);
		}
	}
}
