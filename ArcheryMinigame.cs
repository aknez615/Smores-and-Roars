using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ArcheryMinigame : MonoBehaviour
{
    public ArrowMover arrowMover;
    public RectTransform arrowRect;
    public RectTransform targetAreaRect;

    public TextMeshProUGUI resultText;
    public TextMeshProUGUI attemptsText;

    private int totalShots = 3;
    private int currentShot = 0;
    private int score = 0;
    private bool isGameOver = false;

    void Start()
    {
        
    }

    void Update()
    {
        if (isGameOver)
        {
            Debug.Log("Game is over, ignoring input");
            return;
        }

        if (Input.GetKeyDown(KeyCode.Space))
        {
            Debug.Log("Firing arrow");
            ShootArrow();
            //StartGame();
        }
    }

    private void OnEnable()
    {
        StartGame();
    }

    public void StartGame()
    {
        currentShot = 0;
        score = 0;
        isGameOver = false;
        resultText.text = "";
        attemptsText.text = $"Shots: {currentShot}/{totalShots}";

        arrowMover.ResetArrow();
        arrowMover.ResumeMovement();
    }

    public void OnContinueAfterArchery()
    {
        this.gameObject.SetActive(false);
        if (resultText != null) resultText.text = "";
    }

    void ShootArrow()
    {
        arrowMover.StopMovement();
        currentShot++;

        if (IsArrowInTarget())
        {
            resultText.text = "Hit!";
            score++;
        }

        else
        {
            resultText.text = "Miss!";
        }

        attemptsText.text = $"Shots: {currentShot}/{totalShots}";

        if (currentShot >= totalShots)
        {
            EndGame();
        }

        else
        {
            Invoke(nameof(NextShot), 1.5f);
        }
    }

    void NextShot()
    {
        resultText.text = "";
        arrowMover.ResetArrow();
        arrowMover.ResumeMovement();
    }

    void EndGame()
    {
        isGameOver = true;
        resultText.text = $"Game Over! Hits {score}/{totalShots}";
    }

    bool IsArrowInTarget()
    {
        float arrowX = arrowRect.anchoredPosition.x;
        float targetX = targetAreaRect.anchoredPosition.x;
        float halfTargetWidth = targetAreaRect.rect.width / 2f;

        return Mathf.Abs(arrowX - targetX) <= halfTargetWidth;
    }
}
