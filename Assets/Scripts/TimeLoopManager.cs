using UnityEngine;
using System.Collections;

public class TimeLoopManager : MonoBehaviour
{
    public static TimeLoopManager Instance;//reference so othe rscipts can access mangr
    public Transform player;
    public Transform homeSpawn; //start loop @
    public Transform postOfficeSpawnA; //where to teleport player
    public Transform postOfficeSpawnB;
    public GameObject package; //obj triggers the timeloop
    public GameObject roadblock;
    public GameObject weirdEntity;
    public Transform otherPorch;

    private Transform currentPostOffice;
    private Vector3 originalPackagePosition;
    int loopNum = 0; //how many loops have occured?
    private bool sequenceRunning = false;

    private void Awake()
    {
       Instance = this;
    }
    private void Start()
    {
        currentPostOffice = postOfficeSpawnA;
        originalPackagePosition = package.transform.position;
        roadblock.SetActive(false);
        weirdEntity.SetActive(false);
    }

    public void PickupThePackage()
    {
        if (sequenceRunning) return;
        sequenceRunning = true;
        player.GetComponent<TimeLoopPlayer>().StopRecording();
        StartCoroutine(TeleportSeq());
    }

    IEnumerator TeleportSeq() // after package pickup then teleport and rewind
    {
        yield return new WaitForSeconds(.5f);
        player.GetComponent<Rigidbody2D>().position = currentPostOffice.position;
        yield return new WaitForSeconds(1f);
        player.GetComponent<TimeLoopPlayer>().StartRewind();
    }

    public void NewLoop()
    {
        loopNum++;
        player.GetComponent<Rigidbody2D>().position = homeSpawn.position; // reset location of player
        
        RandomiseLoop(); //random outcome
        package.SetActive(true);
        sequenceRunning = false;
    }

    void RandomiseLoop()
    {
        roadblock.SetActive(false);
        weirdEntity.SetActive(false);
        package.transform.position = originalPackagePosition;
        currentPostOffice = postOfficeSpawnA;
        int randomEvent = Random.Range(0, 4); //select random number to chose the timeline that happens in teh loop
        switch(randomEvent)
        {
            case 0:
                Debug.Log("Change: package moved"); //moved to a different porch
                package.transform.position = otherPorch.position; break;
            case 1:
                Debug.Log("Change: road block"); 
                roadblock.SetActive(true); break;
            case 2:
                Debug.Log("Change: different post office");  //diff location
                currentPostOffice = postOfficeSpawnB; break;
            case 3:
                Debug.Log("Change: spooky"); //previous tiemline ghost
                weirdEntity.SetActive(true); break;

        }
        Debug.Log("current loop: "+ loopNum);
    }
}
