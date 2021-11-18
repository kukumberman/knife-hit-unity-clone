using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ShopItem : MonoBehaviour
{
	[SerializeField] private Image m_BackgroundImage = null;
    [SerializeField] private Image m_KnifeImage = null;
	[SerializeField] private Button m_Button = null;

	[Header("Colors")]
	[SerializeField] private Color m_LockedColor = Color.black;
	[SerializeField] private Color m_OpenedColor = Color.blue;
	[SerializeField] private Color m_SelectedColor = Color.green;

	private Sprite m_KnifeSprite = null;

	public Button Button => m_Button;

	public void UpdateSprite(Sprite sprite)
	{
		m_KnifeSprite = sprite;
	}

	public void UpdateVisual(bool isSelected, bool isOpened)
	{
		m_BackgroundImage.color = isSelected ? m_SelectedColor : (isOpened ? m_OpenedColor : m_LockedColor);

		m_KnifeImage.sprite = m_KnifeSprite;
	}
}
