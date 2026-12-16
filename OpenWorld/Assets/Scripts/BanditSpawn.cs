using UnityEngine;

public class BanditSpawn : MonoBehaviour
{
    public GameObject piratePrefab;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void SpawnPirates()
    {
        Instantiate(piratePrefab, transform.position, Quaternion.identity);
    }
}
