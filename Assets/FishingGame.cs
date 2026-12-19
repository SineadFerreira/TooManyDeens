using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class FishingGame : MonoBehaviour
{
    [SerializeField] private Animator animator; //animate fish bar


    [SerializeField] private Inventory  _inventory;
    [SerializeField] private GameObject _fishgame;
    [SerializeField] private GameObject _leftclick;
    [SerializeField] private GameObject _fishbar;
    [SerializeField] private GameObject _spawnPoint;
    [SerializeField] private GameObject fishPrefab;

    private Image _frontBar;

    

    bool canfish = false;
    bool isfishing = false;
    
    void Start()
    {
        _leftclick = GameObject.Find("LeftClick");
        _leftclick.SetActive(false);

        _frontBar = GameObject.Find("Bar").GetComponent<Image>();
        _fishbar.SetActive(false);


    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetMouseButtonDown(0) && canfish)
        {
            StartCoroutine(FishGame());

        }
        
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;

        _leftclick.SetActive(true);
        _leftclick.GetComponentInChildren<TextMeshProUGUI>().text = "Start Fishing";
        canfish = true;
    }
    private void OnTriggerExit(Collider other)
    {
        if (!other.CompareTag("Player")) return;

        _leftclick.SetActive(false);
        canfish=false;
        _fishbar.SetActive(false);
        isfishing = false; 
    }

    private IEnumerator FishGame()
    {
        isfishing = true;
        canfish = false;
        yield return new WaitForSeconds(0.1f);
        _fishbar.SetActive(true);
        _frontBar.rectTransform.sizeDelta = new Vector2(0, 100);
        int x = 0;
       
        while(isfishing)
        {
            yield return null;

            if (Input.GetMouseButtonDown(0))
            {
                animator.SetTrigger("Click");
                x += 10;
                _frontBar.rectTransform.sizeDelta = new Vector2(x, 100);
            }
            if (x >= 100)
            {
                _frontBar.rectTransform.sizeDelta = new Vector2(100, 100);
                _fishbar.SetActive(false);

                _inventory.addfish(1); //will scale on upgrades
                Vector3 spawnPosition = _spawnPoint.transform.position + new Vector3(0, _inventory.getfish() * 0.15f, 0);

                GameObject newFish = Instantiate(fishPrefab, spawnPosition, Quaternion.identity);
                newFish.transform.rotation = Quaternion.Euler(0, 80, 0);
                _inventory.spawnedFishStack.Add(newFish);

                yield return new WaitForSeconds(0.1f);
                canfish = true;
                isfishing =false; break;

                
            }
        }
   
    }



}
