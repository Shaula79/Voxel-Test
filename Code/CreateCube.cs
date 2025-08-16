using System.Collections;
using System.Collections.Generic;
using Unity.Mathematics;
using UnityEngine;
using static UnityEngine.Mesh;

[RequireComponent(typeof(MeshFilter))]
[RequireComponent(typeof(MeshRenderer))]
[RequireComponent(typeof(MeshCollider))]

public class CreateCube : MonoBehaviour
{
    private MeshData meshData = new MeshData();

    private void OnEnable()
    {

        meshData.ClearData();

        for(int i = 0; i < vertices.Length; i++)
        {
            meshData.vertices.Add(vertices[i]);
        }
        for (int i = 0; i < triangles.Length; i++)
        {
            meshData.triangles.Add(triangles[i]);
        }

        meshData.UploadMesh();

        GetComponent<MeshFilter>().mesh = meshData.mesh;
        
    }

    Vector3[] vertices = new Vector3[]
    {
        new Vector3(0,0,0), // 0
        new Vector3(1,0,0), // 1
        new Vector3(0,1,0), // 2
        new Vector3(1,1,0), // 3
        new Vector3(0,0,1), // 4
        new Vector3(1,0,1), // 5
        new Vector3(0,1,1), // 6
        new Vector3(1,1,1)  // 7
    };

    int[] triangles = new int[]
    {   
        //front Z-
        0,2,1, 
        1,2,3,
        
        //right X-
        0,4,2, 
        4,6,2,

        //left X+
        1,3,5,
        3,7,5,

        //back Z+
        4,5,6,
        5,7,6,

        //top Y+
        3,2,7,
        2,6,7,

        //bottom Y-
        0,1,4,
        1,5,4
    };

}
