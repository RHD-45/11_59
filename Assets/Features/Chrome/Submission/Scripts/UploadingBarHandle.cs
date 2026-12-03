using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UploadingBarHandle : MonoBehaviour
{
    [Header("Settings")]
    public Slider progressSlider;          // Kéo Slider của bạn vào đây
    public float totalDuration = 60f;      // Tổng thời gian chạy: 1 phút (60s)
    public float tiltAngle = 9.6f;        // Âm -9.6 độ: đầu trái cố định, đầu phải chúc xuống
    public float tiltSpeed = 12f;          // Tốc độ nghiêng/trả góc

    [Header("Progress Milestones (%)")]
    public List<float> milestones = new List<float>() { 25f, 60f, 0f, 45f, 60f, 0f, 85f, 100f };

    private float elapsedTime = 0f;
    private bool isCompleted = false;

    void Start()
    {
        if (progressSlider == null)
            progressSlider = GetComponent<Slider>();

        // Đặt tâm xoay (Pivot) ở đầu bên trái (0, 0.5) làm bản lề cố định
        SetPivotWithoutMoving(progressSlider.GetComponent<RectTransform>(), new Vector2(0f, 0.5f));

        progressSlider.minValue = 0f;
        progressSlider.maxValue = 100f;
        progressSlider.value = 0f;

        StartCoroutine(RunTrollProgress());
    }

    void Update()
    {
        if (!isCompleted)
            elapsedTime += Time.deltaTime;
    }

    private IEnumerator RunTrollProgress()
    {
        if (milestones == null || milestones.Count == 0) yield break;

        float currentVal = 0f;

        float totalDelta = 0f;
        float temp = 0f;
        foreach (float m in milestones)
        {
            totalDelta += Mathf.Abs(m - temp);
            temp = m;
        }

        for (int i = 0; i < milestones.Count; i++)
        {
            float targetVal = milestones[i];
            float delta = Mathf.Abs(targetVal - currentVal);

            float stepDuration = (i == milestones.Count - 1)
                ? Mathf.Max(0.5f, totalDuration - elapsedTime)
                : (delta / totalDelta) * totalDuration;

            bool isDropping = targetVal < currentVal;

            yield return StartCoroutine(MoveSlider(currentVal, targetVal, stepDuration, isDropping));
            currentVal = targetVal;
        }

        progressSlider.transform.localRotation = Quaternion.identity;
        progressSlider.value = 100f;
        isCompleted = true;
    }

    private IEnumerator MoveSlider(float startVal, float endVal, float duration, bool isDropping)
    {
        float timer = 0f;
        Quaternion targetRot = isDropping ? Quaternion.Euler(0f, 0f, tiltAngle) : Quaternion.identity;

        while (timer < duration)
        {
            timer += Time.deltaTime;
            float t = Mathf.Clamp01(timer / duration);

            progressSlider.transform.localRotation = Quaternion.Lerp(
                progressSlider.transform.localRotation, 
                targetRot, 
                Time.deltaTime * tiltSpeed
            );

            float curveT = isDropping ? (t * t) : Mathf.SmoothStep(0f, 1f, t);
            progressSlider.value = Mathf.Lerp(startVal, endVal, curveT);

            yield return null;
        }

        progressSlider.value = endVal;
    }

    private void SetPivotWithoutMoving(RectTransform rect, Vector2 newPivot)
    {
        if (rect == null) return;
        Vector2 deltaPivot = newPivot - rect.pivot;
        Vector3 deltaPosition = new Vector3(
            deltaPivot.x * rect.rect.width * rect.localScale.x,
            deltaPivot.y * rect.rect.height * rect.localScale.y,
            0f
        );
        rect.pivot = newPivot;
        rect.localPosition += deltaPosition;
    }

    public bool IsCompleted()
    {
        return isCompleted;
    }
}