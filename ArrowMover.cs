using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ArrowMover : MonoBehaviour
{
    public float moveSpeed = 300f;
    public float moveRange = 200f;
    private float direction = 1f;

    private RectTransform rectTransform;
    private float startX;
    private bool isStopped = false;

    private void Start()
    {
        rectTransform = GetComponent<RectTransform>();
        startX = rectTransform.anchoredPosition.x;
    }

    private void Update()
    {
        if (isStopped) return;

        Vector2 pos = rectTransform.anchoredPosition;
        pos.x += direction * moveSpeed * Time.deltaTime;

        if (Mathf.Abs(pos.x - startX) >= moveRange)
        {
            direction *= -1f;
            pos.x = Mathf.Clamp(pos.x, startX - moveRange, startX + moveRange);
        }

        rectTransform.anchoredPosition = pos;
    }

    public void StopMovement() => isStopped = true;
    public void ResumeMovement() => isStopped = false;

    public void ResetArrow()
    {
        rectTransform.anchoredPosition = new Vector2(startX, rectTransform.anchoredPosition.y);
    }
}
