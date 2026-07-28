using System.Collections.Generic;
using UnityEngine;

public class Spawner : MonoBehaviour
{
    private const float ScaleReductionFactor = 2f;
    private const float ChanceReductionFactor = 2f;
    private const float ForceScaleFactor = 3f;
    private const float RadiusScaleFactor = 2f;

    [SerializeField] private Cube _cubePrefab;
    [SerializeField] private ParticleSystem _effect;
    [SerializeField] private float _baseExplosionForce;
    [SerializeField] private float _baseExplosionRadius;

    private void Start()
    {
        Cube[] cubes = FindObjectsOfType<Cube>();

        foreach (var cube in cubes)
            cube.OnClicked += HandleCubeClicked;
    }

    private void HandleCubeClicked(Cube cube)
    {
        if (GetChanceSpawn(cube))
        {
            List<Rigidbody> newRigidbodies = SpawnCube(cube, Randomize.GetRandomCubeCount());
            ExplodeSpawnedCubes(newRigidbodies, cube);
        }
        else
        {
            ExplodeNearbyCubes(cube);
        }

        Instantiate(_effect, cube.transform.position, cube.transform.rotation);
        Destroy(cube.gameObject);
    }

    private List<Rigidbody> SpawnCube(Cube cube, int countCube)
    {
        List<Rigidbody> spawnedCubes = new();

        for (int i = 0; i < countCube; i++)
        {
            Cube newCube = Instantiate(_cubePrefab, cube.transform.position, cube.transform.rotation);
            newCube.transform.localScale = cube.transform.localScale / ScaleReductionFactor;
            newCube.Initialize(cube.ChanceSeparation / ChanceReductionFactor);
            newCube.Renderer.material.color = new Color(Random.value, Random.value, Random.value);
            newCube.OnClicked += HandleCubeClicked;

            spawnedCubes.Add(newCube.Rigidbody);
        }

        return spawnedCubes;
    }

    private void ExplodeSpawnedCubes(List<Rigidbody> explodableObjects, Cube cube)
    {
        foreach (Rigidbody explodableObject in explodableObjects)
            explodableObject.AddExplosionForce(_baseExplosionForce, cube.transform.position, _baseExplosionRadius);
    }

    private void ExplodeNearbyCubes(Cube cube)
    {
        Vector3 position = cube.transform.position;
        float force = _baseExplosionForce * ForceScaleFactor / cube.transform.localScale.x;
        float radius = _baseExplosionRadius * RadiusScaleFactor / cube.transform.localScale.x;

        foreach (Rigidbody explodableObject in GetExplodableCubes(position, radius, cube.Rigidbody))
            explodableObject.AddExplosionForce(force, position, radius);
    }

    private List<Rigidbody> GetExplodableCubes(Vector3 position, float radius, Rigidbody exclude)
    {
        Collider[] hits = Physics.OverlapSphere(position, radius);

        List<Rigidbody> cubes = new();

        foreach (Collider hit in hits)
            if (hit.attachedRigidbody != null && hit.attachedRigidbody != exclude)
                cubes.Add(hit.attachedRigidbody);

        return cubes;
    }

    private bool GetChanceSpawn(Cube cube) => Randomize.IsChanceSuccessful(cube.ChanceSeparation);
}