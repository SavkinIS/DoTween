using DG.Tweening;
using UnityEngine;

public class Scaller : MonoBehaviour
{
    [SerializeField] private float _duration = 2f;
    [SerializeField] private Vector3 _scaleRate = Vector3.one;

    private void Start()
    {
        transform.DOScale(transform.lossyScale + _scaleRate, _duration).SetLoops(-1, LoopType.Incremental);
    }
}