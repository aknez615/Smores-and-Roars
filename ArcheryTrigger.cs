using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ArcheryTrigger : MonoBehaviour
{
    public GameObject promptUI; //Prompt "Press E to Fish"
    public GameObject archeryMinigameUI;
    public GameObject archeryManager;

    private bool playerInZone = false;
    private bool canPlay = true; //Change to false when making it so Bary only allows fishing after talking to him

    private void Start()
    {
        if (promptUI != null)
        {
            promptUI.SetActive(false);
        }
    }

    private void Update()
    {
        if (playerInZone && canPlay && Input.GetKeyDown(KeyCode.E))
        {
            StartArchery();
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        Debug.Log("Something entered trigger: " + other.name);

        if (other.CompareTag("Player") && CompareTag("ArcheryGame"))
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
        if (other.CompareTag("Player") && CompareTag("ArcheryGame"))
        {
            playerInZone = false;
            if (promptUI != null)
            {
                promptUI.SetActive(false);
            }
        }
    }

    void StartArchery()
    {
        if (archeryMinigameUI != null)
        {
            archeryMinigameUI.SetActive(true);
        }

        if (archeryManager != null)
        {
            archeryManager.SetActive(true);
            ArcheryMinigame minigame = archeryManager.GetComponent<ArcheryMinigame>();

            if (minigame != null)
            {
                minigame.StartGame();
            }

            else
            {
                Debug.LogWarning("ArcheryMinigame component not found on archery manager");
            }
        }

        if (promptUI != null)
        {
            promptUI.SetActive(false);
        }

        Debug.Log("Archery started!");
    }
}
