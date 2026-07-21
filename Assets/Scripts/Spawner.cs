using System.Collections.Generic;
using UnityEngine;

public class Spawner : MonoBehaviour
{
    private const float ScaleReductionFactor = 2f;
    private const float ChanceReductionFactor = 2f;
    
    [SerializeField] private GameObject _cubePrefab;

    public List<Rigidbody> SpawnCube(Vector3 parentPosition, Vector3 parentScale, Quaternion parentRotation, float parentChance)
    {
        int countCube = Randomize.GetRandomCubeCount();
        List<Rigidbody> spawnedCubes = new();

        for (int i = 0; i < countCube; i++)
        {
            GameObject newCube = Instantiate(_cubePrefab, parentPosition, parentRotation);
            newCube.transform.localScale = parentScale / ScaleReductionFactor;
            newCube.GetComponent<Cube>().Initialize(parentChance/ ChanceReductionFactor);
            newCube.GetComponent<Renderer>().material.color = new Color(Random.value, Random.value, Random.value);
            
            spawnedCubes.Add(newCube.GetComponent<Rigidbody>());
        }

        return spawnedCubes;
    }
}
