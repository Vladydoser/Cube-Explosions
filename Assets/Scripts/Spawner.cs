using System.Collections.Generic;
using UnityEngine;

public class Spawner : MonoBehaviour
{
    private const float ScaleReductionFactor = 2f;
    private const float ChanceReductionFactor = 2f;

    [SerializeField] private Cube _cubePrefab;
    [SerializeField] private ParticleSystem _effect;
    [SerializeField] private float _explosionForce;
    [SerializeField] private float _explosionRadius;

    private void Start()
    {
        Cube[] cubes = FindObjectsOfType<Cube>();

        foreach(var cube in cubes)
            cube.OnDestroyed += HandleCubeDestroyed;
    }

    private List<Rigidbody> SpawnCube(Cube.CubeDestroyedInfo info)
    {
        int countCube = Randomize.GetRandomCubeCount();
        List<Rigidbody> spawnedCubes = new();

        for (int i = 0; i < countCube; i++)
        {
            Cube newCube = Instantiate(_cubePrefab, info.Position, info.Rotation);
            newCube.transform.localScale = info.Scale / ScaleReductionFactor;
            newCube.Initialize(info.Chance / ChanceReductionFactor);
            newCube.Renderer.material.color = new Color(Random.value, Random.value, Random.value);
            newCube.OnDestroyed += HandleCubeDestroyed;

            spawnedCubes.Add(newCube.Rigidbody);
        }

        return spawnedCubes;
    }

    private void HandleCubeDestroyed(Cube.CubeDestroyedInfo info)
    {
        List<Rigidbody> newRigidbodies = SpawnCube(info);
        Explode(newRigidbodies, info);
        Instantiate(_effect, info.Position, info.Rotation);
    }

    private void Explode(List<Rigidbody> explodableObjects, Cube.CubeDestroyedInfo info)
    {
        foreach (Rigidbody explodableObject in explodableObjects)
            explodableObject.AddExplosionForce(_explosionForce, info.Position, _explosionRadius);
    }
}