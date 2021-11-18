using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WoodBlock : MonoBehaviour
{
    [SerializeField] private float m_RotateSpeed = 30;

    [SerializeField] private Transform m_ObstaclesParent = null;

    private float m_ElapsedTime = 0;

    private float m_Angle = 0;

    public Transform ObstaclesParent => m_ObstaclesParent;

    private void Update()
    {
        m_ElapsedTime += m_RotateSpeed * Time.deltaTime;

        m_Angle = m_ElapsedTime % 360;

        transform.rotation = Quaternion.AngleAxis(m_Angle, Vector3.back);
    }
}
