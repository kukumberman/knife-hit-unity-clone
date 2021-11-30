using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

public class GameplayManager : MonoBehaviour
{
	public class OnKnifeCountChangedEventArgs
	{
		public int CurrentAmount;
		public int MaxAmount;

		public OnKnifeCountChangedEventArgs(int currentAmount, int maxAmount)
		{
			CurrentAmount = currentAmount;
			MaxAmount = maxAmount;
		}
	}

	public class OnLevelStartedEventArgs
	{
		public int LevelIndex { get; }

		public SerializedLevel Level { get; }

		public bool IsBoss { get; }

		public OnLevelStartedEventArgs(SerializedLevel level, int index, bool isBoss)
		{
			Level = level;
			LevelIndex = index;
			IsBoss = isBoss;
		}
	}

	public event Action<OnLevelStartedEventArgs> OnLevelStarted = null;

	public event Action<OnKnifeCountChangedEventArgs> OnKnifeCountChanged = null;

	public event Action OnLevelCompleted = null;

	public event Action OnGameFailure = null;

	[SerializeField] private int m_MoneyAppleHitReward = 5;
	[SerializeField] private int m_StageCount = 5;

	[Header("Levels")]
	[SerializeField] private bool m_IsRandomizedLevels = true;
	[SerializeField] private TextAsset m_Config = null;
	[SerializeField] private int m_SelectedLevelIndex = 0;

	private KnifeThrower m_KnifeThrower = null;
	private Wallet m_Wallet = null;
	private ScoreHandler m_ScoreHandler = null;

	private int m_CurrentKnifeCount = 0;
	private int m_MaxKnifeCount = 0;

	private bool IsKnifeAllowed = true;

	private int m_LevelIndex = 0;

	private SerializedLevelData m_LevelData = null;

	public int StageCount => m_StageCount;

	private void Awake()
	{
		m_KnifeThrower = FindObjectOfType<KnifeThrower>();
		m_Wallet = FindObjectOfType<Wallet>();
		m_ScoreHandler = FindObjectOfType<ScoreHandler>();

		m_LevelData = JsonUtility.FromJson<SerializedLevelData>(m_Config.text);

		if (m_IsRandomizedLevels)
		{
			var shuffled = Extensions.Shuffle(m_LevelData.Collection.ToArray());
			m_LevelData.Collection = new List<SerializedLevel>(shuffled);
		}
	}

	private void OnEnable()
	{
		m_KnifeThrower.OnKnifeSpawned += M_KnifeThrower_OnKnifeSpawned;
	}

	private void OnDisable()
	{
		m_KnifeThrower.OnKnifeSpawned -= M_KnifeThrower_OnKnifeSpawned;
	}

	private void Start()
	{
		SpawnLevel();
	}

	private void Update()
	{
		if (HasClicked())
		{
			HandleClick();
		}
	}

	public void HandleClick()
	{
		if (!IsKnifeAllowed) return;

		if (m_CurrentKnifeCount == 0) return;

		m_KnifeThrower.Throw();

		if (m_CurrentKnifeCount > 1)
		{
			m_KnifeThrower.CreateKnife();
		}

		m_CurrentKnifeCount -= 1;
		SyncKnifes();
	}

	private void SpawnLevel()
	{
		SerializedLevel level = m_IsRandomizedLevels ? m_LevelData.Collection[m_LevelIndex % m_LevelData.Collection.Count] : m_LevelData.Collection[m_SelectedLevelIndex];

		OnLevelStarted?.Invoke(new OnLevelStartedEventArgs(level, m_LevelIndex, IsCurrentLevelBoss(m_LevelIndex)));

		m_CurrentKnifeCount = m_MaxKnifeCount = level.KnifeCount;

		m_KnifeThrower.CreateKnife();
	}

	private bool IsCurrentLevelBoss(int levelIndex)
	{
		return (levelIndex + 1) % m_StageCount == 0 && levelIndex > 0;
	}

	private bool HasClicked()
	{
		return Input.GetKeyDown(KeyCode.Q);
	}

	private void SyncKnifes()
	{
		OnKnifeCountChanged?.Invoke(new OnKnifeCountChangedEventArgs(m_CurrentKnifeCount, m_MaxKnifeCount));
	}

	private void M_KnifeThrower_OnKnifeSpawned(ThrowableKnife knife)
	{
		knife.OnKnifeHit += OnKnifeHit;
		knife.OnAppleHit += OnAppleHit;
		knife.OnWoodHit += OnWoodHit;
	}

	private void OnKnifeHit(ThrowableKnife knife)
	{
		knife.OnKnifeHit -= OnKnifeHit;

		IsKnifeAllowed = false;

		this.InvokeDelayed(1, () => OnGameFailure?.Invoke());
	}

	private void OnAppleHit(ThrowableKnife knife)
	{
		knife.OnAppleHit -= OnAppleHit;

		m_Wallet.AddOrSubtractValue(m_MoneyAppleHitReward);
	}

	private void OnWoodHit(ThrowableKnife knife)
	{
		knife.OnWoodHit -= OnWoodHit;

		m_ScoreHandler.AddScore(1);
		
		if (m_CurrentKnifeCount == 0)
		{
			m_LevelIndex++;

			OnLevelCompleted?.Invoke();

			this.InvokeDelayed(1, SpawnLevel);
		}
	}
}
