using DG.Tweening;
using UnityEngine;

public class Rotator : MonoBehaviour
{
    [SerializeField] private float _duration = 2f;
    [SerializeField] private Vector3 _direction;

    private void Start()
    {
        transform.DORotate(_direction, _duration).SetLoops(-1, LoopType.Incremental);
    }
}