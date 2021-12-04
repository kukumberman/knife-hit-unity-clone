using System.Collections;
using System.Collections.Generic;
using System.IO;
using System;
using UnityEngine;

public class SaveManager : MonoBehaviour
{
    public event Action<SaveData> OnSaveLoaded = null;

    private const string m_SaveKey = "SAVE_DATA";

	private SaveData m_SaveData = new SaveData();

	public SaveData Data => m_SaveData;

	private void Start()
	{
		Load();
	}

	public void Save()
	{
		string json = JsonUtility.ToJson(m_SaveData, true);

		if (Application.isEditor)
		{
			File.WriteAllText(GetSavePathForPC(), json);
		}
		else
		{
			PlayerPrefs.SetString(m_SaveKey, json);
		}
	}

	private void Load()
	{
		if (Application.isEditor)
		{
			if (File.Exists(GetSavePathForPC()))
			{
				string json = File.ReadAllText(GetSavePathForPC());
				m_SaveData = JsonUtility.FromJson<SaveData>(json);
			}
		}
		else
		{
			if (PlayerPrefs.HasKey(m_SaveKey))
			{
				string json = PlayerPrefs.GetString(m_SaveKey);
				m_SaveData = JsonUtility.FromJson<SaveData>(json);
			}
		}

		OnSaveLoaded?.Invoke(m_SaveData);
	}

	private string GetSavePathForPC()
	{
		return Path.Combine(Application.persistentDataPath, m_SaveKey + ".json");
	}
}
