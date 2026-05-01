using DG.Tweening;
using UnityEngine;

public class Mover : MonoBehaviour
{
    [SerializeField] private float _duration = 2f;
    [SerializeField] private Vector3 _direction;
    
    private void Start()
    {
        transform.DOMove(_direction, _duration).SetEase(Ease.Linear).SetLoops(-1, LoopType.Incremental);
    }
}
