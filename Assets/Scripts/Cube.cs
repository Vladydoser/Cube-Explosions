using System;
using UnityEngine;

public class Cube : MonoBehaviour
{
    public readonly struct CubeDestroyedInfo
    {
        public readonly Vector3 Position;
        public readonly Quaternion Rotation;
        public readonly Vector3 Scale;
        public readonly float Chance;

        public CubeDestroyedInfo(Vector3 position, Quaternion rotation, Vector3 scale, float chance)
        {
            Position = position;
            Rotation = rotation;
            Scale = scale;
            Chance = chance;
        }
    }

    [SerializeField, Range(0f, 100f)] private float _chanceSeparation;

    private bool _isInitialized = false;

    public Renderer Renderer { get; private set; }
    public Rigidbody Rigidbody { get; private set; }

    public event Action<CubeDestroyedInfo> OnDestroyed;

    private void Awake()
    {
        Renderer = GetComponent<Renderer>();
        Rigidbody = GetComponent<Rigidbody>();
    }

    private void OnDestroy()
    {
        OnDestroyed = null;
    }

    public void Initialize(float chance)
    {
        if (_isInitialized)
            return;

        _chanceSeparation = chance;
        _isInitialized = true;
    }

    public void HandleClick()
    {

        if (Randomize.IsChanceSuccessful(_chanceSeparation))
        {
            var info = new CubeDestroyedInfo(transform.position, transform.rotation, transform.localScale, _chanceSeparation);
            OnDestroyed?.Invoke(info);
        }

        Destroy(gameObject);
    }
}