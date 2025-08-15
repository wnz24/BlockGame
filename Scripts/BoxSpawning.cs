using UnityEngine;
using UnityEngine.SceneManagement;

public class BoxSpawning : MonoBehaviour
{

    public GameObject BoxPrefab;
    public GameObject StarPrefab;
    public int column = 5;
    public float spawnSpace = 2f;
    public float spawnY = 7f;
    public float spawnZ = -0.5f;
    public float minX = -7.5f;
    public float maxX = 7.5f;
    public float starSpawnChance = 0.3f;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        InvokeRepeating("SpawnRow", 1f, 3f);
    }

    // Update is called once per frame
    void Update()
    {
     
    }
    void SpawnRow()
    {
        
            float emptySpace = Random.Range(0, column);
           

        for(int i = 0; i < column; i++)
        {
            float totalwidth = spawnSpace * (column - 1);
            float startX = -totalwidth / 2f;
            float xPos = startX + (i * spawnSpace);

            if (i == emptySpace)
            {
                if(Random.value < starSpawnChance)
                {
                    Vector3 spawnPOS = new Vector3(xPos, spawnY, spawnZ);
                    
                    Instantiate(StarPrefab, spawnPOS, Quaternion.identity);
                    Debug.Log("Star Created");
                }
                continue;
                
            }
            

            
            Vector3 SpawnPOS = new Vector3(xPos, spawnY,spawnZ);
             
            
            Instantiate(BoxPrefab,SpawnPOS, Quaternion.identity);

            
        }
    }
   
}
