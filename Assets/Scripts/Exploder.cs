using System.Collections.Generic;
using UnityEngine;

public class Exploder : MonoBehaviour
{
    public void Explode(List<Cube> explodableCubes, Vector3 position, float force, float radius)
    {
        foreach (Cube explodableCube in explodableCubes)
            explodableCube.Rigidbody.AddExplosionForce(force, position, radius);
    }
}
