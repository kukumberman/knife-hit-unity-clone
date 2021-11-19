using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class StageIcon : MonoBehaviour
{
    [SerializeField] private Image m_Image = null;

    [Header("Colors")]
    [SerializeField] private Color m_ActiveColor = Color.yellow;
    [SerializeField] private Color m_InactiveColor = Color.white;

    [Header("Sprites")]
    [SerializeField] private Sprite m_DefaultSprite = null;
    [SerializeField] private Sprite m_BossSprite = null;

    public void UpdateSprite(bool isBoss)
	{
        m_Image.sprite = isBoss ? m_BossSprite : m_DefaultSprite;
        int size = isBoss ? 100 : 50;
        (m_Image.transform as RectTransform).sizeDelta = Vector2.one * size;
	}

    public void UpdateColor(bool active)
	{
        m_Image.color = active ? m_ActiveColor : m_InactiveColor;
	}
}
