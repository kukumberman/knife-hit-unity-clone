using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class KnifeIcon : MonoBehaviour
{
	[SerializeField] private Image m_Image = null;

    public void UpdateVisual(bool active)
	{
		m_Image.color = active ? Color.white : Color.black;
	}
}
