using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Windows;

public class CannerInput : MonoBehaviour
{
    private int fish = 0;

    private int maxFish = 10;

    [SerializeField] private Transform input;
    [SerializeField] private List<Transform> inputSlots;
    [SerializeField] private List<GameObject> heldFish;

    [SerializeField] private Canvas inputCanvas;
    private TextMeshProUGUI inputFishText;


    

    // Start is called before the first frame update
    void Start()
    {
        inputFishText = inputCanvas.GetComponentInChildren<TextMeshProUGUI>();
        foreach (Transform child in input) //input slots
        {
            inputSlots.Add(child);
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Fish")) return;
        GameObject fishObject = other.gameObject;
        if (heldFish.Contains(fishObject)) return; // if table has this fish already
       
        if(fish < maxFish)
        {
            Console.WriteLine("fish: " + fish);
            fishObject.GetComponent<Draggable>().snap = true; //allow snap when dragging fish

            Rigidbody rb = other.attachedRigidbody; //remove rigidbody
            if (!rb.isKinematic)
            {
                rb.velocity = Vector3.zero;
                rb.angularVelocity = Vector3.zero;
            }
            rb.isKinematic = true;

            if (fish < 10) //room for fish on table visually
            {
                fish++;
                heldFish.Add(fishObject);
                Transform slot = inputSlots[heldFish.Count - 1];
                fishObject.transform.SetPositionAndRotation(slot.position, slot.rotation);

            }
            else //add fish but not model
            {
                fish++;
                Destroy(fishObject); //remove fish
            }


            inputFishText.text = fish.ToString(); //update UI
        }    
     
    }

    private void OnTriggerExit(Collider other)
    {
        if (!other.CompareTag("Fish")) return;

    }
}
