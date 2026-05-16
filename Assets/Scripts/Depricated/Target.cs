using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Target : MonoBehaviour
{
    public Color hitColor = Color.red;
    private Color originalColor;
    private SpriteRenderer sr;

    void Start()
    {
        sr = GetComponent<SpriteRenderer>();
        originalColor = sr.color;
    }

    // Called when raycast hits this target
    public void OnHit()
    {
        sr.color = hitColor;
        Invoke(nameof(ResetColor), 0.2f); // flash back after 0.2s
    }

    void ResetColor()
    {
        sr.color = originalColor;
    }
}

