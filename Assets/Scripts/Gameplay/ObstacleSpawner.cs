using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ObstacleSpawner : MonoBehaviour
{
    [SerializeField] private float m_Radius = 1;

    [Header("Prefabs")]
    [SerializeField] private GameObject m_KnifePrefab = null;
    [SerializeField] private GameObject m_ApplePrefab = null;

    private GameplayManager m_GameplayManager = null;

    private WoodBlock m_Wood = null;

	private void Awake()
	{
        m_GameplayManager = FindObjectOfType<GameplayManager>();
        m_Wood = FindObjectOfType<WoodBlock>();
	}

	private void OnEnable()
	{
		m_GameplayManager.OnLevelStarted += M_GameplayManager_OnLevelStarted;
	}

	private void OnDisable()
	{
		m_GameplayManager.OnLevelStarted -= M_GameplayManager_OnLevelStarted;
    }

    private void M_GameplayManager_OnLevelStarted(GameplayManager.OnLevelStartedEventArgs args)
    {
        m_Wood.ObstaclesParent.DestoryChilds();

        Spawn(args.Level.Obstacles);
    }

    private void Spawn(SerializedObstacle[] obstacles)
	{
        for (int i = 0, length = obstacles.Length; i < length; i++)
        {
            SerializedObstacle obstacle = obstacles[i];

            float angle = obstacle.Angle * Mathf.Deg2Rad;
            Vector3 pos = Vector3.zero;
            pos.x = Mathf.Sin(angle) * m_Radius;
            pos.y = Mathf.Cos(angle) * m_Radius;
            pos += m_Wood.ObstaclesParent.position;

            Quaternion rot = Quaternion.AngleAxis(obstacle.Angle, Vector3.back);

            if (obstacle.IsKnife())
            {
                Instantiate(m_KnifePrefab, pos, rot, m_Wood.ObstaclesParent);
            }
            else if (obstacle.IsApple())
            {
                Instantiate(m_ApplePrefab, pos, rot, m_Wood.ObstaclesParent);
            }
        }
    }
}
