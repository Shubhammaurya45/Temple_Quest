using System;
using System.Collections;
using System.Collections.Generic;
using Unity.Mathematics;
using UnityEngine;

public class ObstacleGenerator : MonoBehaviour
{
    private LevelGenerator levelGenerator;
    [SerializeField] private GameObject[] obstaclePrefab;
    [Header("Coin Prefab")]
    [SerializeField] private GameObject coinPrefab;
    [SerializeField] private float[] obstacleSpawnPos;
   
    List<GameObject> obstacleList=new List<GameObject>();
    private List<int> avalableLen = new List<int>{0,1,2};
    


    void Start()
    {
        levelGenerator=FindFirstObjectByType<LevelGenerator>();
        if (levelGenerator.groundSpawnList.Count > 3) SpawnObstacle();
        SpawnCoin();
    }

    private int SelectLen()
    {
        int availableLenIndex=UnityEngine.Random.Range(0,avalableLen.Count);
        int selectedLen=avalableLen[availableLenIndex];
        avalableLen.RemoveAt(availableLenIndex);
        return selectedLen;

    }

    private  void SpawnObstacle()
    {
        if(avalableLen.Count<=0) return;
        for(int i=0; i < avalableLen.Count; i++)
        {
            int selectedLen=SelectLen();
            int obstaclePrefabIndex = UnityEngine.Random.Range(0, obstaclePrefab.Length);
            GameObject currentObstaclePrefab=obstaclePrefab[obstaclePrefabIndex];
            Vector3 currentObstacleSpawnPos=new Vector3(obstacleSpawnPos[selectedLen],transform.position.y+0.46f,transform.position.z);
            GameObject obstacle=Instantiate(currentObstaclePrefab,currentObstacleSpawnPos,quaternion.identity,this.transform); 
            obstacleList.Add(obstacle); 
        }
    }

    private void SpawnCoin()
    {
        if(avalableLen.Count<=0) return;
        for (int i = 0; i < avalableLen.Count; i++)
        {
            int selectedLen =SelectLen();
            int spawnCoin = UnityEngine.Random.Range(2, 6);
            for(int j = 0; j < spawnCoin; j++)
            {
                Vector3 coinSpawnPos=new Vector3(obstacleSpawnPos[selectedLen],transform.position.y+1f,transform.position.z+j);
                Instantiate(coinPrefab,coinSpawnPos,Quaternion.identity,this.transform);
            }
        }
    }


    

}
