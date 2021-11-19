using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

public class ShopManager : MonoBehaviour
{
	public event Action OnReady = null;
	public event Action OnItemPurchased = null;
	public event Action OnItemChanged = null;

    [SerializeField] private int m_KnifePrice = 250;
	[SerializeField] private Sprite[] m_KnifeSprites = null;

	public int KnifePrice => m_KnifePrice;

	private SaveManager m_SaveManager = null;
	private Wallet m_Wallet = null;

	private SaveData m_SaveData = null;

	public bool IsReady { get; private set; }

	private void Awake()
	{
		m_SaveManager = FindObjectOfType<SaveManager>();
		m_Wallet = FindObjectOfType<Wallet>();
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

		IsReady = true;

		OnReady?.Invoke();
	}

	public void UnlockRandom()
	{
		if (!m_Wallet.HasEnoughValue(m_KnifePrice)) return;

		List<int> uniqueIndexes = new List<int>();

		for (int i = 0, length = ItemsCount(); i < length; i++)
		{
			if (!IsItemOpened(i))
			{
				uniqueIndexes.Add(i);
			}
		}

		int random = UnityEngine.Random.Range(0, uniqueIndexes.Count);
		int randomItemIndex = uniqueIndexes[random];

		m_SaveData.KnifeCollectionIndexes.Add(randomItemIndex);
		m_SaveData.KnifeCollectionIndexes.Sort();

		m_Wallet.AddOrSubtractValue(-KnifePrice);

		OnItemPurchased?.Invoke();
	}

	public bool IsAllKnifesUnlocked()
	{
		return m_SaveData.KnifeCollectionIndexes.Count == ItemsCount();
	}

	public Sprite GetCurrentKnifeSprite()
	{
		return GetKnifeSprite(m_SaveData.CurrentKnifeIndex);
	}

	public Sprite GetKnifeSprite(int index)
	{
		return m_KnifeSprites[index];
	}

	public int ItemsCount()
	{
		return m_KnifeSprites.Length;
	}

	public bool IsItemOpened(int index)
	{
		return m_SaveData.KnifeCollectionIndexes.Contains(index);
	}

	public bool IsItemSelected(int index)
	{
		return m_SaveData.CurrentKnifeIndex == index;
	}

	public void ClickHandler(int index)
	{
		if (IsItemOpened(index))
		{
			if (m_SaveData.CurrentKnifeIndex != index)
			{
				m_SaveData.CurrentKnifeIndex = index;
				m_SaveManager.Save();

				OnItemChanged?.Invoke();
			}
		}
	}
}
