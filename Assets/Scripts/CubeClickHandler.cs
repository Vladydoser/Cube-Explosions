using System.Collections.Generic;
using UnityEngine;

public class CubeClickHandler : MonoBehaviour
{
    private const float ForceScaleFactor = 3f;
    private const float RadiusScaleFactor = 2f;

    [SerializeField] private ParticleSystem _effect;
    [SerializeField] private Exploder _exploder;
    [SerializeField] private Spawner _spawner;
    [SerializeField] private CubeSelector _cubeSelector;
    [SerializeField] private NearbyCubesFinder _nearbyCubesFinder;
    [SerializeField] private float _baseExplosionForce;
    [SerializeField] private float _baseExplosionRadius;

    private void OnEnable() => _cubeSelector.OnCubeSelected += HandleCubeClicked;
    private void OnDisable() => _cubeSelector.OnCubeSelected -= HandleCubeClicked;

    private void HandleCubeClicked(Cube cube)
    {
        Vector3 position = cube.transform.position;


        if (IsSpawnAllowed(cube))
        {
            List<Cube> newCubes = _spawner.SpawnCube(cube, Randomize.GetRandomCubeCount());
            Physics.SyncTransforms();
            _exploder.Explode(newCubes, position, _baseExplosionForce, _baseExplosionRadius);
        }
        else
        {
            float force = _baseExplosionForce * ForceScaleFactor / cube.transform.localScale.x;
            float radius = _baseExplosionRadius * RadiusScaleFactor / cube.transform.localScale.x;

            List<Cube> nearbyCubes = _nearbyCubesFinder.FindNearbyCubes(position, radius, cube.Rigidbody);
            _exploder.Explode(nearbyCubes, position, force, radius);
        }

        Instantiate(_effect, cube.transform.position, cube.transform.rotation);
        Destroy(cube.gameObject);
    }

    private bool IsSpawnAllowed(Cube cube) => Randomize.IsChanceSuccessful(cube.ChanceSeparation);
}
