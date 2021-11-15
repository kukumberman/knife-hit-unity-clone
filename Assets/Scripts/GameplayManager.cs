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

	public event Action<OnKnifeCountChangedEventArgs> OnKnifeCountChanged = null;

	public event Action OnGameFailure = null;

    public TextAsset config = null; //todo

    private ObstacleSpawner m_ObstacleSpawner = null;
	private KnifeThrower m_KnifeThrower = null;

	private int m_CurrentKnifeCount = 0;
	private int m_MaxKnifeCount = 0;

	private bool IsKnifeAllowed = true;

	private void Awake()
	{
		m_ObstacleSpawner = FindObjectOfType<ObstacleSpawner>();
		m_KnifeThrower = FindObjectOfType<KnifeThrower>();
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
		SerializedLevel level = JsonUtility.FromJson<SerializedLevel>(config.text);
		m_ObstacleSpawner.Spawn(level.Obstacles);

		m_CurrentKnifeCount = m_MaxKnifeCount = level.KnifeCount;
		SyncKnifes();
	}

	private void Update()
	{
		if (!IsKnifeAllowed) return;

		if (HasClicked())
		{
			m_KnifeThrower.Throw();

			m_CurrentKnifeCount -= 1;
			SyncKnifes();
		}
	}

	private bool HasClicked()
	{
		return Input.GetKeyDown(KeyCode.Mouse0);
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

		OnGameFailure?.Invoke();

		IsKnifeAllowed = false;
	}

	private void OnAppleHit(ThrowableKnife knife)
	{
		knife.OnAppleHit -= OnAppleHit;

		// todo: money
	}

	private void OnWoodHit(ThrowableKnife knife)
	{
		knife.OnWoodHit -= OnWoodHit;

		//todo: score

		//if last hit - go next
	}
}
