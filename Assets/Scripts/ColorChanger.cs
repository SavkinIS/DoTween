
using DG.Tweening;
using UnityEngine;
using Random = UnityEngine.Random;

public class ColorChanger : MonoBehaviour
{
    [SerializeField] private float _duration = 1.5f;
    [SerializeField] private MeshRenderer _meshRenderer;

    private void Start()
    {
        ChangeColor();
    }

    private void ChangeColor()
    {
        _meshRenderer.material.DOColor(Random.ColorHSV(), _duration)
            .OnComplete(ChangeColor);
    }
}
