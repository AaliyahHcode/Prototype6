using UnityEngine;
using System.Collections.Generic;

public class GhostReplay : MonoBehaviour
{
    private List<Vector3> recordedPath; //previous players path
    private int currentIndex = 0;
    public void SetPath(List<Vector3> path)
    {
        recordedPath = new List<Vector3>(path);
        currentIndex = 0;
        if(recordedPath.Count > 0)
        {
            transform.position = recordedPath[0]; //start where player started
        }
    }
    // Update is called once per frame
    void FixedUpdate()
    {
        if (recordedPath == null) return;

        if (currentIndex >= recordedPath.Count)
        {
            Destroy(gameObject);//get rid of ghost path when done
            return;
        }

        transform.position = recordedPath[currentIndex]; //previous path
        currentIndex++;
    }
}
