using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting.Antlr3.Runtime.Misc;
using UnityEngine;

public class Canning : MonoBehaviour
{

    [SerializeField] private GameObject _leftclick;
    [SerializeField] private GameObject _rightclick;
    [SerializeField] private Camera camera;
    [SerializeField] private PlayerController pController;
    [SerializeField] private GameObject cameraPos;


    Vector3 originalPos;
    Quaternion originalRotation;

    // Start is called before the first frame update
    void Start()
    {
     

        _leftclick = GameObject.Find("LeftClick");
        _rightclick = GameObject.Find("RightClick");
        _rightclick.SetActive(false);
    }
    bool canCan = false;
    bool isCanning = false;

    // Update is called once per frame
    void Update()
    {
        if (Input.GetMouseButtonDown(0) && canCan)
        {
            StartCanning();
            canCan = false;
        }
        if(Input.GetMouseButtonDown(1) && isCanning)
        {
            camera.transform.position = originalPos;
            camera.transform.rotation = originalRotation;
            pController.canMove = true;
            pController.freeMouse = false;
           isCanning = false;
            canCan = true;
            _leftclick.SetActive(true);
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
            _rightclick.SetActive(false);

        }
    }
    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;

        _leftclick.SetActive(true);
        _leftclick.GetComponentInChildren<TextMeshProUGUI>().text = "Start Canning";
        canCan = true;
    }
    private void OnTriggerExit(Collider other)
    {
        if (!other.CompareTag("Player")) return;
        _leftclick.SetActive(false);
        canCan = false;
        isCanning = false;
    }

    private void StartCanning()
    {
        _rightclick.SetActive(true);
        isCanning = true;
        _leftclick.SetActive(false);
        canCan = false; //double to be safe
        originalPos = camera.transform.position;
        originalRotation = camera.transform.rotation;
        pController.canMove = false;
        pController.freeMouse = true;

        camera.transform.position = cameraPos.transform.position;
        camera.transform.rotation = cameraPos.transform.rotation;

      
    }
}
