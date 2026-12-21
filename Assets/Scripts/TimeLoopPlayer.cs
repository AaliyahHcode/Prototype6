using UnityEngine;
using System.Collections.Generic;
using System.Collections;
public class TimeLoopPlayer : MonoBehaviour
{
   
    [System.Serializable]
    public class PlayerSnapShot  //save the data of this moment in time and each object from this becomes a snapshot/screenshot
    {
        public Vector3 position;
    }

    public float moveSpeed = 1.5f;
    public GameObject ghostprefab; // trail that foloowed previous path
    public List<PlayerSnapShot> snapshots = new List<PlayerSnapShot>();
    private bool isRewinding = false;
    private bool isRecording = true;
    private bool sequenceStarted = false;
    private Rigidbody2D rb;

    private Vector2 movement; //keyboard

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }
    void Update()
    {
        movement.x = Input.GetAxisRaw("Horizontal");
        movement.y = Input.GetAxisRaw("Vertical");
        if (!isRewinding)
        {
            SaveSnapshot(); //save if not rewind
        }
    }

    void FixedUpdate()
    {
        if (isRewinding || sequenceStarted) return; //stop regular movement during rewind
        Vector2 nextPosition = rb.position + movement.normalized * moveSpeed * Time.fixedDeltaTime; // move player round town

        rb.MovePosition(nextPosition);

        if (isRecording)
        {
            SaveSnapshot(); //save if not rewinding
        }
    }

    void SaveSnapshot()
    {
        snapshots.Add(new PlayerSnapShot { position = transform.position, });

        if (snapshots.Count > 2000)
        {
            snapshots.RemoveAt(0); //to prevnet the list from getting bigger only keep the recent snaps

        }
    }

    public void StopRecording()
    {
        isRecording = false; //when pacage collected stop record
        sequenceStarted = true; //player move stop
    }
    public void StartRewind()
    {
        if (isRewinding) return; //dont have multiple rewinds all  playing at once
        StartCoroutine(RewindCoroutine());
    }

    IEnumerator RewindCoroutine()
    {
        isRewinding = true;
        isRecording = false;
        //save previous path for trail
        List<Vector3> ghostPath = new List<Vector3>();
        foreach(PlayerSnapShot snapShot in snapshots)
        {
            ghostPath.Add(snapShot.position);
        }

        for (int i = snapshots.Count -1; i >= 0; i -= 6) //looping backwards through snapshots
        {
            rb.position = snapshots[i].position; //move to recorded position
            yield return new WaitForFixedUpdate(); 
        }
        // remove old data after rewind is done then make the normal gameplay active and start new time loop
        snapshots.Clear();
        
        TimeLoopManager.Instance.NewLoop();

        if ((ghostprefab != null && ghostPath.Count > 0))
        {
            GameObject ghost = Instantiate(ghostprefab, ghostPath[0], Quaternion.identity);
            GhostReplay replay = ghost.GetComponent<GhostReplay>();

            if(replay != null )
            {
                replay.SetPath(ghostPath);
            }
        }
        isRewinding = false;
        sequenceStarted = false;
        isRecording = true; //record new timeline
    }

}

