using UnityEngine;

public class TriggerChar : MonoBehaviour
{
    public Vector3 offset;
    public void Translate()
    {
        transform.Translate(offset);
    }
        // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
