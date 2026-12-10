using UnityEngine;

public class Sandık_kotrol : MonoBehaviour
{
    public GameObject chest;
    [SerializeField]Terrain terrain;
    [SerializeField]BoxCollider spawnArena;
    void Start()
    {
        float randX = terrain.terrainData.size.x;
        float randZ = terrain.terrainData.size.x;
        float positionX = terrain.transform.position.x;
        float positionZ = terrain.transform.position.z;
        /*for(int i = 0; i < 10; i++)
        {
            Instantiate(chest, new Vector3(Random.Range(positionX,positionX+randX),0.5f, Random.Range(positionZ,positionZ+randZ)),Quaternion.identity);
        }
        */
        for (int i = 0; i<100; i++)
        {
            Instantiate(chest,new Vector3(Random.Range(spawnArena.bounds.min.x, spawnArena.bounds.max.x),0.5f,Random.Range(spawnArena.bounds.min.z, spawnArena.bounds.max.z)),Quaternion.identity);
        }
    }

    void Update()
    {
        
    }
}
