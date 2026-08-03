using System.Collections.Generic;
using UnityEngine;

public class Spawner : MonoBehaviour
{
    private const float ScaleReductionFactor = 2f;
    private const float ChanceReductionFactor = 2f;
    private const float ForceScaleFactor = 3f;
    private const float RadiusScaleFactor = 2f;

    [SerializeField] private List<Cube> _startingCubes;
    [SerializeField] private Cube _cubePrefab;
    [SerializeField] private ParticleSystem _effect;
    [SerializeField] private float _baseExplosionForce;
    [SerializeField] private float _baseExplosionRadius;

    private void Start()
    {
        foreach (var cube in _startingCubes)
            cube.OnClicked += HandleCubeClicked;
    }

    private void HandleCubeClicked(Cube cube)
    {
        Vector3 position = cube.transform.position;
        float force = _baseExplosionForce * ForceScaleFactor / cube.transform.localScale.x;
        float radius = _baseExplosionRadius * RadiusScaleFactor / cube.transform.localScale.x;

        if (GetChanceSpawn(cube))
        {
            List<Cube> newCubes = SpawnCube(cube, Randomize.GetRandomCubeCount());
            Explode(newCubes, position, _baseExplosionForce, _baseExplosionRadius);

        }
        else
        {
            Explode(GetExplodableCubes(position, radius, cube.Rigidbody), position, force, radius);
        }

        Instantiate(_effect, cube.transform.position, cube.transform.rotation);
        Destroy(cube.gameObject);
    }

    private List<Cube> SpawnCube(Cube cube, int countCube)
    {
        List<Cube> spawnedCubes = new();

        for (int i = 0; i < countCube; i++)
        {
            Cube newCube = Instantiate(_cubePrefab, cube.transform.position, cube.transform.rotation);
            newCube.transform.localScale = cube.transform.localScale / ScaleReductionFactor;
            newCube.Initialize(cube.ChanceSeparation / ChanceReductionFactor);
            newCube.Renderer.material.color = new Color(Random.value, Random.value, Random.value);
            newCube.OnClicked += HandleCubeClicked;

            spawnedCubes.Add(newCube);
        }

        return spawnedCubes;
    }

    private void Explode(List<Cube> explodableCubes,Vector3 position, float force, float radius)
    {
        foreach (Cube explodableCube in explodableCubes)
            explodableCube.Rigidbody.AddExplosionForce(force, position, radius);
    }

    private List<Cube> GetExplodableCubes(Vector3 position, float radius, Rigidbody exclude)
    {
        Collider[] hits = Physics.OverlapSphere(position, radius);

        List<Cube> cubes = new();

        foreach (Collider hit in hits)
            if(hit.transform.gameObject.TryGetComponent(out Cube cube) && cube.Rigidbody != exclude)
                cubes.Add(cube);

        return cubes;
    }

    private bool GetChanceSpawn(Cube cube) => Randomize.IsChanceSuccessful(cube.ChanceSeparation);
}