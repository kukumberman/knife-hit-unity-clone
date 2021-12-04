using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ScoreMenuLabel : MonoBehaviour
{
	[SerializeField] private Text m_Label = null;

    private SaveManager m_SaveManager = null;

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
		m_Label.text = data.MaxScore.ToString();
	}
}
