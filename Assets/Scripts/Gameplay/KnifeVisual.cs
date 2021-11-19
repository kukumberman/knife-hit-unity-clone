using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class KnifeVisual : MonoBehaviour
{
	[SerializeField] private SpriteRenderer m_SpriteRenderer = null;

    private ShopManager m_Shop = null;

	private void Awake()
	{
		m_Shop = FindObjectOfType<ShopManager>();

		if (m_Shop.IsReady)
		{
			UpdateSprite();
		}
	}

	private void OnEnable()
	{
		m_Shop.OnReady += UpdateSprite;
		m_Shop.OnItemChanged += UpdateSprite;
	}

	private void OnDisable()
	{
		m_Shop.OnReady -= UpdateSprite;
		m_Shop.OnItemChanged -= UpdateSprite;
	}

	private void UpdateSprite()
	{
		m_SpriteRenderer.sprite = m_Shop.GetCurrentKnifeSprite();
	}
}
