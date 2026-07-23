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

        foreach (var cube in cubes)
            cube.OnClicked += HandleCubeClicked;
    }

    private void HandleCubeClicked(Cube cube)
    {
        if (GetChanceSpawn(cube))
        {
            List<Rigidbody> newRigidbodies = SpawnCube(cube, Randomize.GetRandomCubeCount());
            Explode(newRigidbodies, cube);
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

    private void Explode(List<Rigidbody> explodableObjects, Cube cube)
    {
        foreach (Rigidbody explodableObject in explodableObjects)
            explodableObject.AddExplosionForce(_explosionForce, cube.transform.position, _explosionRadius);
    }

    private bool GetChanceSpawn(Cube cube) => Randomize.IsChanceSuccessful(cube.ChanceSeparation);
}