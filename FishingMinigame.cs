using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class FishingMinigame : MonoBehaviour
{
    public RectTransform catchBar;
    public RectTransform fishIcon;
    public RectTransform fishingZone;
    public Slider catchProgressBar;

    public GameObject catchResultUI;
    public TextMeshProUGUI catchResultText;

    public List<Fish> fishPool;
    public Image catchResultImage;

    public float catchBarSpeed = 300f;
    public float fishMoveSpeed = 100f;
    public float progressGainRate = 0.5f;
    public float progressLoseRate = 0.3f;

    public bool gameActive = false;

    private float zoneTop;
    private float zoneBottom;

    private void Start()
    {
        zoneTop = fishingZone.position.y + fishingZone.rect.height / 2;
        zoneBottom = fishingZone.position.y - fishingZone.rect.height / 2;
    }

    private void Update()
    {
        HandleCatchBar();
        MoveFish();
        CheckCatchProgress();

        if (!this.gameObject.activeSelf)
        {
            Debug.Log("Fishing Minigame is disabled");
        }
    }

    void HandleCatchBar()
    {
        Vector3 pos = catchBar.position;

        if (Input.GetKey(KeyCode.Space))
        {
            pos.y += catchBarSpeed * Time.deltaTime;
        }

        else
        {
            pos.y -= catchBarSpeed * Time.deltaTime;
        }

        pos.y = Mathf.Clamp(pos.y, zoneBottom + catchBar.rect.height / 2, zoneTop - catchBar.rect.height / 2);

        catchBar.position = pos;
    }

    void MoveFish()
    {
        Vector3 pos = fishIcon.position;
        pos.y += Mathf.Sin(Time.time * 2f) * fishMoveSpeed * Time.deltaTime;
        pos.y = Mathf.Clamp(pos.y, zoneBottom, zoneTop);
        fishIcon.position = pos;
    }

    void CheckCatchProgress()
    {
        float barTop = catchBar.position.y + catchBar.rect.height / 2;
        float barBottom = catchBar.position.y - catchBar.rect.height / 2;

        bool fishInBar = fishIcon.position.y <= barTop && fishIcon.position.y >= barBottom;

        if (fishInBar)
        {
            catchProgressBar.value += progressGainRate * Time.deltaTime;
        }

        else
        {
            catchProgressBar.value -= progressLoseRate * Time.deltaTime;
        }

        catchProgressBar.value = Mathf.Clamp01(catchProgressBar.value);

        if (catchProgressBar.value >= 1f)
        {
            Debug.Log("Caught the fish!");
            ShowCatchResult();
        }
    }

    void ShowCatchResult()
    {
        if (catchResultUI != null)
        {
            catchResultUI.SetActive(true);

            Fish caughtFish = PickRandomFish();

            catchResultText.text = $"Wow! You caught a {caughtFish.fishName}!";

            if (catchResultImage != null)
            {
                Debug.Log("Setting fish image to: " + caughtFish.fishSprite.name);
                catchResultImage.sprite = caughtFish.fishSprite;
                catchResultImage.enabled = true;
            }
        }

        this.gameObject.SetActive(false);
    }

    public void OnContinueAfterCatch()
    {
        if (catchResultUI != null)
        {
            catchResultUI.SetActive(false);
        }

        catchProgressBar.value = 0f;
        //selectedFish = null;
        gameActive = false;

        Debug.Log("Disabling: " + this.gameObject.name);
        this.gameObject.SetActive(false);
    }

    Fish PickRandomFish()
    {
        float totalWeight = 0f;

        foreach (Fish f in fishPool)
        {
            totalWeight += f.rarity;
        }

        float randomValue = Random.Range(0, totalWeight);

        float cumulative = 0f;

        foreach (Fish f in fishPool)
        {
            cumulative += f.rarity;
            if (randomValue <= cumulative)
            {
                return f;
            }
        }

        return fishPool[0];
    }
}