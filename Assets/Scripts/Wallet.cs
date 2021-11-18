using System.Collections;
using System.Collections.Generic;
using System;
using UnityEngine;

public class Wallet : MonoBehaviour
{
	public event Action<int> OnMoneyChanged = null;
	
	private SaveManager m_SaveManager = null;

	private SaveData m_SaveData = null;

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

	public void AddOrSubtractValue(int value)
	{
		m_SaveData.Money += value;

		Sync();

		m_SaveManager.Save();
	}

	public bool HasEnoughValue(int price)
	{
		return m_SaveData.Money >= price;
	}

	private void Sync()
	{
		OnMoneyChanged?.Invoke(m_SaveData.Money);
	}
	
}
