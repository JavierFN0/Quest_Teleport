using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// GameDev.tv Challenge Club. Got questions or want to share your nifty solution?
// Head over to - http://community.gamedev.tv

public class Teleport : MonoBehaviour
{
    private Transform[] tptargets_list;
    private Collider tpTrigger;
    [SerializeField] GameObject teleportTargets;
    
    [SerializeField] Transform teleportTarget;
    [SerializeField] GameObject player;
    [SerializeField] Light areaLight;
    [SerializeField] Light mainWorldLight;
    
    [Header("Enable or Disable Random Teleport")]
    [SerializeField] private bool random;

    void Start() 
    {
        tpTrigger = GetComponent<Collider>();
        tptargets_list = teleportTargets.GetComponentsInChildren<Transform>();
        areaLight.intensity = 0;
        mainWorldLight.intensity = 0;
        // CHALLENGE TIP: Make sure all relevant lights are turned off until you need them on
        // because, you know, that would look cool.
    }

    void OnTriggerEnter(Collider other) 
    {
        TeleportPlayer();
        IlluminateArea();
        StartCoroutine ("BlinkWorldLight");
        DeactivateObject();
        // Challenge 6: TeleportPlayerRandom();
    }

    void TeleportPlayer()
    {
        if (random)
        {
            int randy =  Random.Range(0, tptargets_list.Length);
            player.transform.position = tptargets_list[randy].transform.position;
            return;
        }
        player.transform.position = teleportTarget.position;
        // code goes here
    }

    void DeactivateObject()
    {
        tpTrigger.enabled = false;
       // code goes here 
    }

    void IlluminateArea()
    {
        areaLight.intensity = 10;
       // code goes here 
    }

    IEnumerator BlinkWorldLight()
    {
        mainWorldLight.intensity = 0.5f;
        yield return new WaitForSeconds(0.1f);
        mainWorldLight.intensity = 0f;
        yield return new WaitForSeconds(0.1f);
        mainWorldLight.intensity = 0.5f;
        yield return new WaitForSeconds(0.1f);
        mainWorldLight.intensity = 0;
    }

}
