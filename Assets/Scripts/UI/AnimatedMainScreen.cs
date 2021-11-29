using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;

public class AnimatedMainScreen : MonoBehaviour
{
    [SerializeField] private Transform m_Logo = null;
    [SerializeField] private Transform m_Knife = null;

    private float m_ElapsedTime = 0;

    private void Update()
    {
        m_ElapsedTime += Time.deltaTime;

        m_Logo.transform.localScale = Vector3.one * Mathf.Sin(m_ElapsedTime).Remap(-1, 1, 0.8f, 1);

        m_Knife.rotation = Quaternion.AngleAxis(Mathf.Sin(m_ElapsedTime * 3) * 10, Vector3.forward);
    }
}
