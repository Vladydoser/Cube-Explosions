using System;
using UnityEngine;

[RequireComponent(typeof(Renderer))]
[RequireComponent(typeof(Rigidbody))]
public class Cube : MonoBehaviour
{
    [SerializeField, Range(0f, 100f)] private float _chanceSeparation;

    private bool _isInitialized = false;

    public float ChanceSeparation { get; private set; }
    public Renderer Renderer { get; private set; }
    public Rigidbody Rigidbody { get; private set; }

    public event Action<Cube> OnClicked;

    private void Awake()
    {
        Renderer = GetComponent<Renderer>();
        Rigidbody = GetComponent<Rigidbody>();
        ChanceSeparation = _chanceSeparation;
    }

    private void OnDestroy() => OnClicked = null;

    public void Initialize(float chance)
    {
        if (_isInitialized)
            return;

        ChanceSeparation = chance;
        _isInitialized = true;
    }

    public void Click() => OnClicked?.Invoke(this);
}