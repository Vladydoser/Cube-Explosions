using System.Collections.Generic;
using UnityEngine;

public class Cube : MonoBehaviour
{
    [SerializeField, Range(0f, 100f)] private float _chanceSeparation;
    [SerializeField] private ParticleSystem _effect;
    [SerializeField] private float _explosionForce;
    [SerializeField] private float _explosionRadius;

    private Vector3 _currentPosition;
    private Vector3 _currentScale;
    private Quaternion _currentRotation;
    private bool _isInitialized = false;
    private Spawner _spawner;

    private void Awake()
    {
        _spawner = FindObjectOfType<Spawner>();
    }

    public void Initialize(float chance)
    {
        if (_isInitialized) return;
        _chanceSeparation = chance;
        _isInitialized = true;
    }

    public void HandleClick()
    {
        _currentPosition = gameObject.transform.position;
        _currentScale = gameObject.transform.localScale;
        _currentRotation = gameObject.transform.rotation;

        if (Randomize.IsChanceSuccessful(_chanceSeparation))
        {
            Explode(_spawner.SpawnCube(_currentPosition, _currentScale, _currentRotation, _chanceSeparation));
            Instantiate(_effect, transform.position, transform.rotation);
        }

        Destroy(gameObject);
    }

    private void Explode(List<Rigidbody> explodableObjects)
    {
        foreach (Rigidbody explodableObject in explodableObjects)
            explodableObject.AddExplosionForce(_explosionForce, _currentPosition, _explosionRadius);
    }
}

