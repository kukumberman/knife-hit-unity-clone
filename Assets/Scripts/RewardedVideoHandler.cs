using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RewardedVideoHandler : MonoBehaviour
{
	[SerializeField] private float m_DelayInMinutes = 5;
	[SerializeField] private int m_MoneyReward = 250;
    [SerializeField] private GameObject m_Container = null;

	private SaveManager m_SaveManager = null;
	private SaveData m_SaveData = null;
	private Wallet m_Wallet = null;

	private YandexSDK m_SDK = null;

	private const string REWARDED_ID = "GIVE_ME_MONEY";

	private void Awake()
	{
		m_SaveManager = FindObjectOfType<SaveManager>();
		m_Wallet = FindObjectOfType<Wallet>();
		m_SDK = FindObjectOfType<YandexSDK>();
	}

	private void OnEnable()
	{
		m_SaveManager.OnSaveLoaded += M_SaveManager_OnSaveLoaded;
		m_SDK.OnRewardedAdvWatched += M_SDK_OnRewardedAdvWatched;
	}

	private void OnDisable()
	{
		m_SaveManager.OnSaveLoaded -= M_SaveManager_OnSaveLoaded;
		m_SDK.OnRewardedAdvWatched -= M_SDK_OnRewardedAdvWatched;
	}

	private void M_SaveManager_OnSaveLoaded(SaveData data)
	{
		m_SaveData = data;
		long difference = GetElapsedTime() - data.LastTimeRewardedVideoWatched;
		bool active = difference > m_DelayInMinutes * 60;
		m_Container.SetActive(active);
	}

	private long GetElapsedTime()
	{
		return new DateTimeOffset(DateTime.Now).ToUnixTimeSeconds();
	}

	public void ClickHandler()
	{
		m_SDK.ShowRewardedAd(REWARDED_ID);
	}

	private void M_SDK_OnRewardedAdvWatched(string id)
	{
		if (id != REWARDED_ID) return;

		m_SaveData.LastTimeRewardedVideoWatched = GetElapsedTime();
		m_Wallet.AddOrSubtractValue(m_MoneyReward);
		m_SaveManager.Save();
		m_Container.SetActive(false);
	}
}
