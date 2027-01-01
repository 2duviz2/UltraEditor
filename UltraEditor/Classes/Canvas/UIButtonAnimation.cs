namespace UltraEditor.Classes.Canvas;

using UnityEngine;

public class UIButtonAnimation : MonoBehaviour
{
    RectTransform rect;

    float startWidth = 0;
    float endWidth = 0;
    float width = 0;
    bool isHolding = false;

    public void Start()
    {
        rect = GetComponent<RectTransform>();

        startWidth = rect.sizeDelta.x;
        endWidth = startWidth + 50;
        width = startWidth;
    }

    public void OnDisable()
    {
        width = startWidth;
        isHolding = false;
    }

    public void Update()
    {
        float lerpTime = Time.unscaledDeltaTime * 10.0f;

        if (isHolding)
        {
            width = Mathf.Lerp(width, endWidth, Mathf.Min(lerpTime, 1.0f));
        }
        else
        {
            width = Mathf.Lerp(width, startWidth, Mathf.Min(lerpTime, 1.0f));
        }

        rect.sizeDelta = new Vector2(
            width,
            rect.sizeDelta.y
        );
    }

    public void Hold(bool value)
    {
        isHolding = value;
    }
}