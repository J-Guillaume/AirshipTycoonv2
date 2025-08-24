using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ProgressBarUI : MonoBehaviour
{ [Header("UI Elements")]
    [SerializeField] private Image progressFill;  // The bar fill image
    [SerializeField] private Image shipIcon;      // Optional moving sprite

    [Header("Test Settings")]
    [SerializeField] private float testDuration = 5f; // in seconds
    [SerializeField] private bool autoTest = true;    // run test automatically?

    private float elapsed = 0f;
    private bool isRunning = false;

    void Start()
    {
        if (autoTest)
        {
            StartBar(testDuration);
        }
    }

    void Update()
    {
        if (!isRunning) return;

        elapsed += Time.deltaTime;
        float progress = Mathf.Clamp01(elapsed / testDuration);

        // Update the bar
        if (progressFill != null)
            progressFill.fillAmount = progress;

        // Move the ship icon along the bar
        if (shipIcon != null && progressFill != null)
        {
            RectTransform fillRect = progressFill.rectTransform;
            float width = fillRect.rect.width;
            shipIcon.rectTransform.localPosition = new Vector3(progress * width, 0, 0);
        }

        // Reset after test
        if (elapsed >= testDuration)
        {
            isRunning = false;
            Debug.Log("Progress Bar Test Complete!");
        }
    }

    public void StartBar(float duration)
    {
        testDuration = duration;
        elapsed = 0f;
        isRunning = true;
    }

}
