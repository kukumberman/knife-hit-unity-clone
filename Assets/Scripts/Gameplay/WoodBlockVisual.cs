using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;

public class WoodBlockVisual : MonoBehaviour
{
    [SerializeField] private SpriteRenderer m_SpriteRenderer = null;

    [SerializeField] private Sprite m_DefaultSprite = null;
	[SerializeField] private bool m_IsBossesRandomized = false;
    [SerializeField] private Sprite[] m_BossSprites = null;

	[Header("Wood Tween Params")]
	[SerializeField] private float m_WoordTweenDuration = 1;
	[SerializeField] private Ease m_WoordTweenEasing = Ease.InOutSine;

	[Header("Obstacles Tween Params")]
	[SerializeField] private float m_ObstaclesTweenDuration = 1;
	[SerializeField] private Ease m_ObstaclesTweenEasing = Ease.InOutSine;

	private GameplayManager m_GameplayManager = null;
	private ObstacleSpawner m_ObstacleSpawner = null;

	private Vector3 m_InitialScale = Vector3.zero;

	private void Awake()
	{
		m_InitialScale = m_SpriteRenderer.transform.localScale;

		m_GameplayManager = FindObjectOfType<GameplayManager>();
		m_ObstacleSpawner = FindObjectOfType<ObstacleSpawner>();

		if (m_IsBossesRandomized)
		{
			Extensions.Shuffle(m_BossSprites);
		}
	}

	private void OnEnable()
	{
		m_GameplayManager.OnLevelStarted += M_GameplayManager_OnLevelStarted;
		m_GameplayManager.OnLevelCompleted += M_GameplayManager_OnLevelCompleted;
		m_ObstacleSpawner.OnSpawnComplete += M_ObstacleSpawner_OnSpawnComplete;
	}

	private void OnDisable()
	{
		m_GameplayManager.OnLevelStarted -= M_GameplayManager_OnLevelStarted;
		m_GameplayManager.OnLevelCompleted -= M_GameplayManager_OnLevelCompleted;
		m_ObstacleSpawner.OnSpawnComplete -= M_ObstacleSpawner_OnSpawnComplete;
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

	private Transform[] GetObstacles()
	{
		WoodBlock wood = GetComponent<WoodBlock>();

		Transform[] array = new Transform[wood.ObstaclesParent.childCount];

		for (int i = 0; i < array.Length; i++)
		{
			array[i] = wood.ObstaclesParent.GetChild(i);
		}

		return array;
	}

	private void M_ObstacleSpawner_OnSpawnComplete()
	{
		Transform wood = m_SpriteRenderer.transform;

		wood.localScale = Vector3.zero;

		foreach (Transform t in GetObstacles())
		{
			t.localScale = Vector3.zero;
		}

		wood.DOScale(m_InitialScale, m_WoordTweenDuration).SetEase(m_WoordTweenEasing).OnComplete(() =>
		{
			foreach (Transform t in GetObstacles())
			{
				t.DOScale(Vector3.one, m_ObstaclesTweenDuration).SetEase(m_ObstaclesTweenEasing);
			}
		});
	}

	private void M_GameplayManager_OnLevelCompleted()
	{
		m_SpriteRenderer.transform.DOScale(0, 1);

		foreach (Transform t in GetObstacles())
		{
			t.DOScale(0, m_ObstaclesTweenDuration).SetEase(m_ObstaclesTweenEasing);
		}
	}
}
