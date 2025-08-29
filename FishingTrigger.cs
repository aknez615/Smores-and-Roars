using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class FishingTrigger : MonoBehaviour
{
    public GameObject promptUI; //Prompt "Press E to Fish"
    public GameObject fishingMinigameUI;
    public GameObject fishingManager;

    private bool playerInZone = false;
    private bool canFish = true; //Change to false when making it so Bary only allows fishing after talking to him

    private void Start()
    {
        if (promptUI != null)
        {
            promptUI.SetActive(false);
        }
    }

    private void Update()
    {
        if (playerInZone && canFish && Input.GetKeyDown(KeyCode.E))
        {
            StartFishing();
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        Debug.Log("Something entered trigger: " + other.name);

        if (other.CompareTag("Player") && CompareTag("Water"))
        {
            playerInZone = true;
            if (promptUI != null)
            {
                promptUI.SetActive(true);
            }
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player") && CompareTag("Water"))
        {
            playerInZone = false;
            if (promptUI != null)
            {
                promptUI.SetActive(false);
            }
        }
    }

    void StartFishing()
    {
        if (fishingMinigameUI != null)
        {
            fishingMinigameUI.SetActive(true);
        }

        if (fishingManager != null)
        {
            fishingManager.SetActive(true);
        }

        if (promptUI != null)
        {
            promptUI.SetActive(false);
        }

        Debug.Log("Fishing started!");
    }
}
