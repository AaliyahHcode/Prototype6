using UnityEngine;
using System.Collections.Generic;

public class TrailGhost : MonoBehaviour //no longer needed
{
    public GameObject ghostPrefab;
    public float interval = .2f;
    float timer;

    // Update is called once per frame
    void Update()
    {
        timer += Time.deltaTime;
        if(timer >= interval)
        {
            Instantiate(ghostPrefab, transform.position, Quaternion.identity);
            timer = 0;
        }
    }
}
