using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ShopVisual : MonoBehaviour
{
	[SerializeField] private GameObject m_Content = null;

	[Header("Items")]
    [SerializeField] private ShopItem m_ShopItemPrefab = null;
	[SerializeField] private Transform m_ItemsParent = null;
	
	[Header("Bottom")]
	[SerializeField] private Button m_BuyRandomItemButton = null;
	[SerializeField] private GameObject m_BottomLabel = null;

	private ShopItem[] m_ShopItems = null;

	private ShopManager m_Shop = null;

	private void Awake()
	{
		m_Shop = FindObjectOfType<ShopManager>();

		m_BuyRandomItemButton.onClick.AddListener(m_Shop.UnlockRandom);

		m_Content.SetActive(false);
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
		UpdateBottom();
	}

	private void M_Shop_OnItemPurchased()
	{
		UpdateItems();

		UpdateBottom();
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

	private void UpdateBottom()
	{
		bool state = m_Shop.IsAllKnifesUnlocked();
		m_BuyRandomItemButton.gameObject.SetActive(!state);
		m_BottomLabel.SetActive(state);
	}
}
