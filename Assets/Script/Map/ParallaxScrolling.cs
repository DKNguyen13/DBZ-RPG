using UnityEngine;

public class ParallaxScrolling : MonoBehaviour
{
    [Header("Stats config")]
    [SerializeField] private float scrollX = 0.1f;
    [SerializeField] private float scrollY = 0;
    private MeshRenderer _meshRenderer;
    private Vector2 _currentOffset;

    void Awake()
    {
        _meshRenderer = GetComponent<MeshRenderer>();
        _currentOffset = _meshRenderer.material.mainTextureOffset;
    }

    void Update()
    {
        AutoScroll();
    }

    private void AutoScroll()
    {
        _currentOffset.x += scrollX * Time.deltaTime;
        _currentOffset.y += scrollY * Time.deltaTime;
        _meshRenderer.material.mainTextureOffset = _currentOffset;
    }
}

