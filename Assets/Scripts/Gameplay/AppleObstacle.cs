using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;

public class AppleObstacle : MonoBehaviour
{
	[SerializeField] private Sprite[] m_Sprites = null;

	[Header("Tween")]
	[SerializeField] private float m_TweenFadeDuration = 1;
	[SerializeField] private float m_TweenMoveDuration = 1;
	[SerializeField] private float m_MoveAmplitude = 1;

    public void Animate()
	{
		var a = CreatePart(0, -1);
		var b = CreatePart(1, 1);

		transform.GetChild(0).gameObject.SetActive(false);

		this.InvokeDelayed(2, () =>
		{
			Destroy(a);
			Destroy(b);
		});
	}

	private GameObject CreatePart(int index, int direction)
	{
		GameObject go = new GameObject();

		SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
		sr.sprite = m_Sprites[index];
		sr.sortingOrder = 15;

		sr.DOFade(0, m_TweenFadeDuration);

		Vector3 target = transform.position + Vector3.right * direction * m_MoveAmplitude - Vector3.up * 1;

		Transform t = go.transform;
		t.DOMove(target, m_TweenMoveDuration).SetEase(Ease.InSine);

		float angle = Random.Range(-180, 180);
		t.DORotate(Vector3.forward * angle, 1, RotateMode.WorldAxisAdd);

		return go;
	}
}
