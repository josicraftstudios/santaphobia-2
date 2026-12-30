using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class Door : MonoBehaviour
{
    public GameObject DoorPrefab;
    public bool Open=false;
    private float AutoClose;
    public void DoorDoDoorStuff()
    {
        Debug.Log("Player Interact with door");
        Open = !Open;
        DoorPrefab.SetActive(!Open);
        AutoClose = 25;
    }

    private void Update()
    {
        if (AutoClose > 0)
        {
            AutoClose -= Time.deltaTime;
            if (AutoClose <= 0)
            {
                Debug.Log("AutoClose");
                Open = false;
                DoorPrefab.SetActive(!Open);
            }
        }
    }
}