using System.Collections.Generic;
using UnityEngine;

public class LevelGenerator : MonoBehaviour
{
    [SerializeField] private GameObject groundPrefab;
    public List<GameObject> groundSpawnList=new List<GameObject>();
    public float groundMoveSpeed=5f;
    private float speedUpInterval=10;
    private float speedIncrement=2f;
    private float nextGroundPos=10;
    private float timer=0f;

    private void Update()
    {
        timer+=Time.deltaTime;
        GenerateGround();
        MoveGround();    
    }

    private void GenerateGround()
    {
        if (groundSpawnList.Count < 15) SpawnGround();         
    }
    void SpawnGround()
    {
        float lastGround=groundSpawnList.Count;
        Vector3 groundSpawnPos = new Vector3(transform.position.x, transform.position.y,lastGround*nextGroundPos);
        GameObject newGround = Instantiate(groundPrefab, groundSpawnPos, Quaternion.identity, this.transform);
        groundSpawnList.Add(newGround);    
    }
    private void MoveGround()
    {
        if (timer > speedUpInterval && groundMoveSpeed!=0)
        {
            groundMoveSpeed+=speedIncrement;
            timer=0;
        }
        for (int i = 0; i < groundSpawnList.Count; i++)
        {
            GameObject ground= groundSpawnList[i];
            ground.transform.Translate(Vector3.back*groundMoveSpeed*Time.deltaTime);
            DestroyGround(ground);
            
        }
    }
    public void StopMovement()
    {
        groundMoveSpeed=0;
    }

    private void DestroyGround(GameObject ground)
    {
        if (ground.transform.position.z <= Camera.main.transform.position.z - 10)
        {
            groundSpawnList.Remove(ground);
            Destroy(ground);
        }
    }

}
