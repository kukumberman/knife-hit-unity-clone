using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class MoneyLabel : MonoBehaviour
{
	[SerializeField] private string m_DisplayFormat = "{0}";
	[SerializeField] private Text m_Label = null;

    private Wallet m_Wallet = null;

	private void Awake()
	{
		m_Wallet = FindObjectOfType<Wallet>();
	}

	private void OnEnable()
	{
		m_Wallet.OnMoneyChanged += M_Wallet_OnMoneyChanged;
	}

	private void OnDisable()
	{
		m_Wallet.OnMoneyChanged -= M_Wallet_OnMoneyChanged;
	}

	private void M_Wallet_OnMoneyChanged(int value)
	{
		m_Label.text = string.Format(m_DisplayFormat, value);
	}
}
