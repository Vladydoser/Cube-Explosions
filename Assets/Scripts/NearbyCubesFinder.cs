using System.Collections.Generic;
using UnityEngine;

public class NearbyCubesFinder : MonoBehaviour
{
    public List<Cube> FindNearbyCubes(Vector3 position, float radius, Rigidbody exclude)
    {
        Collider[] hits = Physics.OverlapSphere(position, radius);

        List<Cube> cubes = new();

        foreach (Collider hit in hits)
            if (hit.transform.TryGetComponent(out Cube cube) && cube.Rigidbody != exclude)
                cubes.Add(cube);

        return cubes;
    }
}
