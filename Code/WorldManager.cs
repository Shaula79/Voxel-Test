using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;

public class WorldManager : MonoBehaviour
{
    public Material worldMaterial; // Material for blocks

    private Chunk chunk; // used to store the current chunk being loaded

    public int chunkSize = 16; // chunk size

    public int renderDistance = 16; // render distance

    public float generationTime = 0.01f; // amount of time in seconds that is dedicated to loading chunks each frame

    List<Vector3> renderingOrder; // list of positions for chunks to load around the player, lower in the list is prioritized first

    public GameObject player; // used to track player position

    void Start()
    {
        // used to tracking chunk load times
        //loadStart = Time.realtimeSinceStartup;
        //finished = false;

        // computing the rendering order based on the initial render distance
        renderingOrder = getRenderingOrder();

        cx = 0;
        cy = 0;
        cz = 0;

        // initializing the first chunk
        playerChunk = new Vector3(player.transform.position.x - player.transform.position.x % chunkSize, 0, player.transform.position.z - player.transform.position.z % chunkSize);
        chunkLoadPosition = new Vector3((renderingOrder[chunkIndex].x * chunkSize) + playerChunk.x, 0, (renderingOrder[chunkIndex].z * chunkSize) + playerChunk.z);

        nextChunk = new GameObject("Chunk " + chunkLoadPosition.x + " " + chunkLoadPosition.z);
        nextChunk.layer = 6;
        nextChunk.transform.parent = transform;
        nextChunk.transform.position = new Vector3(chunkLoadPosition.x, 0, chunkLoadPosition.z);
        chunk = nextChunk.AddComponent<Chunk>();
        chunk.Initialize(worldMaterial, Vector3.zero);


    }

    int cx, cy, cz, chunkIndex = 0;

    //bool newChunk;
    GameObject nextChunk; // used to load chunks
    Vector3 chunkLoadPosition; // position of the chunk currently being loaded, factors in player position
    int chunksLoaded; // counts number of chunks loaded

    public Vector3 playerChunk; // position of chunk the player is currently in

    void Update()
    {
        // calculating player chunk
        playerChunk = new Vector3(player.transform.position.x - player.transform.position.x % chunkSize, 0 , player.transform.position.z - player.transform.position.z % chunkSize);

        
        if (chunksLoaded <= renderingOrder.Count) // not all chunks rendered
        {
            float startTime = Time.realtimeSinceStartup; // timing loop

            while (Time.realtimeSinceStartup < startTime + generationTime) // loop runs as long as generationTime is set
            {
                
                if (cx < chunkSize) // looping through x axis
                {
                    if (cz < chunkSize) // looping through z axis
                    {
                        // looping through y axis
                        float yHeight = ((Mathf.Sin((float)(chunkLoadPosition.x + cx) / 16) * 8) +
                            (Mathf.Sin((float)(chunkLoadPosition.z + cz) / 16) * 8)) + 16;
                        for (int y = 0; y < yHeight; y++)
                        {
                            chunk[new Vector3(cx, y, cz)] = new Voxel() { ID = 1 }; // placing voxels in chunk
                        }
                        cx++;
                    }
                    else
                    {
                        // finalizing chunk
                        chunkIndex++;
                        chunk.generateMesh();
                        chunk.UploadMesh();
                        chunksLoaded++;

                        if (chunkIndex < renderingOrder.Count) // more chunks to load
                        {
                            // new chunk
                            cx = 0;
                            cy = 0;
                            cz = 0;

                            chunkLoadPosition = new Vector3((renderingOrder[chunkIndex].x * chunkSize), 0, 
                                (renderingOrder[chunkIndex].z * chunkSize));
                                
                            nextChunk = new GameObject("Chunk " + chunkLoadPosition.x + " " + chunkLoadPosition.z);
                            nextChunk.layer = 6;
                            nextChunk.transform.parent = transform;
                            nextChunk.transform.position = new Vector3(chunkLoadPosition.x, 0, chunkLoadPosition.z);
                            chunk = nextChunk.AddComponent<Chunk>();
                            chunk.Initialize(worldMaterial, Vector3.zero);
                        } else
                        {
                            chunkIndex = 0;
                        }
                    }
                }
                else
                {
                    cx = 0;
                    cz++;
                }
            }
        }
    }

    List<Vector3> getRenderingOrder()
    {
        List<Vector3> renderingOrder = new List<Vector3>();
        for (int x = (-renderDistance / 2); x < renderDistance / 2; x++)
        {
            for (int z = -renderDistance / 2; z < renderDistance / 2; z++)
            {
                if (Vector2.Distance(new Vector2(x, z), Vector2.zero) <= renderDistance/2)
                {
                    Vector3 temp = new Vector3(x, Vector2.Distance(new Vector2(x, z), Vector2.zero), z);
                    bool inserted = false;
                    for (int i = 0; i < renderingOrder.Count; i++)
                    {
                        if(temp.y <= renderingOrder[i].y)
                        {
                            inserted = true;
                            renderingOrder.Insert(i, temp);
                            break;
                        }
                    }
                    if (!inserted)
                    {
                        renderingOrder.Add(temp);
                    }
                }
            }
        }

        for(int i = 0; i < renderingOrder.Count; i++)
        {
            renderingOrder[i].Set(renderingOrder[i].x, 0, renderingOrder[i].z);
        }

        
        return renderingOrder;
    }
}
