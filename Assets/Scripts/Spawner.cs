using System.Collections.Generic;
using UnityEngine;

public class Spawner : MonoBehaviour
{
    private const float ScaleReductionFactor = 2f;
    private const float ChanceReductionFactor = 2f;

    [SerializeField] private Cube _cubePrefab;

    public List<Cube> SpawnCube(Cube cube, int countCube)
    {
        List<Cube> spawnedCubes = new();

        for (int i = 0; i < countCube; i++)
        {
            Cube newCube = Instantiate(_cubePrefab, cube.transform.position, cube.transform.rotation);
            newCube.transform.localScale = cube.transform.localScale / ScaleReductionFactor;
            newCube.Initialize(cube.ChanceSeparation / ChanceReductionFactor);
            newCube.Renderer.material.color = new Color(Random.value, Random.value, Random.value);

            spawnedCubes.Add(newCube);
        }

        return spawnedCubes;
    }
}