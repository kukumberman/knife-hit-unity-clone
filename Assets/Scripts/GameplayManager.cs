using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameplayManager : MonoBehaviour
{
    public TextAsset config = null; //todo

    private ObstacleSpawner m_ObstacleSpawner = null;
	private KnifeThrower m_KnifeThrower = null;

	private void Awake()
	{
		m_ObstacleSpawner = FindObjectOfType<ObstacleSpawner>();
		m_KnifeThrower = FindObjectOfType<KnifeThrower>();
	}
    
	private void Start()
	{
		SerializedLevel level = JsonUtility.FromJson<SerializedLevel>(config.text);
		m_ObstacleSpawner.Spawn(level.Obstacles);
	}

	private void Update()
	{
		if (HasClicked())
		{
			m_KnifeThrower.Throw();
		}
	}

	private bool HasClicked()
	{
		return Input.GetKeyDown(KeyCode.Mouse0);
	}
}
