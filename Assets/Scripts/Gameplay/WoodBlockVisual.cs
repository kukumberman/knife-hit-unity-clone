using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WoodBlockVisual : MonoBehaviour
{
    [SerializeField] private SpriteRenderer m_SpriteRenderer = null;

    [SerializeField] private Sprite m_DefaultSprite = null;
    [SerializeField] private Sprite[] m_BossSprites = null;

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
		if (args.IsBoss)
		{
			int spriteIndex = Mathf.FloorToInt(args.LevelIndex / m_GameplayManager.StageCount);

			spriteIndex %= m_BossSprites.Length;

			m_SpriteRenderer.sprite = m_BossSprites[spriteIndex];
		}
		else
		{
			m_SpriteRenderer.sprite = m_DefaultSprite;
		}
	}
}
