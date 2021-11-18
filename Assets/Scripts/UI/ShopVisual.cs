using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ShopVisual : MonoBehaviour
{
    [SerializeField] private ShopItem m_ShopItemPrefab = null;
	[SerializeField] private Transform m_ItemsParent = null;

	private ShopItem[] m_ShopItems = null;

	private ShopManager m_Shop = null;

	private void Awake()
	{
		m_Shop = FindObjectOfType<ShopManager>();
	}

	private void OnEnable()
	{
		m_Shop.OnReady += M_Shop_OnReady;
		m_Shop.OnItemPurchased += M_Shop_OnItemPurchased;
	}

	private void OnDisable()
	{
		m_Shop.OnReady -= M_Shop_OnReady;
		m_Shop.OnItemPurchased -= M_Shop_OnItemPurchased;
	}

	private void M_Shop_OnReady()
	{
		SpawnItems();
		UpdateItems();
	}

	private void M_Shop_OnItemPurchased()
	{
		UpdateItems();
	}

	private void SpawnItems()
	{
		m_ItemsParent.DestoryChilds();

		m_ShopItems = new ShopItem[m_Shop.ItemsCount()];

		for (int i = 0; i < m_ShopItems.Length; i++)
		{
			ShopItem item = Instantiate(m_ShopItemPrefab, m_ItemsParent);

			item.UpdateSprite(m_Shop.GetKnifeSprite(i));
			int k = i;
			item.Button.onClick.AddListener(() => {
				m_Shop.ClickHandler(k);
				UpdateItems();
			});

			m_ShopItems[i] = item;
		}
	}

	private void UpdateItems()
	{
		for (int i = 0; i < m_ShopItems.Length; i++)
		{
			m_ShopItems[i].UpdateVisual(m_Shop.IsItemSelected(i), m_Shop.IsItemOpened(i));
		}
	}
}
