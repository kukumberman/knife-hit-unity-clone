using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ObstacleSpawner : MonoBehaviour
{
    [SerializeField] private float m_Radius = 1;
    [SerializeField] private Transform m_ObstacleParent = null;

    [Header("Prefabs")]
    [SerializeField] private GameObject m_KnifePrefab = null;
    [SerializeField] private GameObject m_ApplePrefab = null;

    public void Spawn(SerializedObstacle[] obstacles)
	{
        for (int i = 0, length = obstacles.Length; i < length; i++)
        {
            SerializedObstacle obstacle = obstacles[i];

            float angle = obstacle.Angle * Mathf.Deg2Rad;
            Vector3 pos = Vector3.zero;
            pos.x = Mathf.Sin(angle) * m_Radius;
            pos.y = Mathf.Cos(angle) * m_Radius;
            pos += m_ObstacleParent.position;

            Quaternion rot = Quaternion.AngleAxis(obstacle.Angle, Vector3.back);

            if (obstacle.IsKnife())
            {
                Instantiate(m_KnifePrefab, pos, rot, m_ObstacleParent);
            }
            else if (obstacle.IsApple())
            {
                Instantiate(m_ApplePrefab, pos, rot, m_ObstacleParent);
            }
        }
    }
}
