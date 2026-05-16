using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FlipSprite : MonoBehaviour
{
    public SpriteRenderer spriteRenderer;
    public Transform firePoint;

    void Update()
    {
        if (PauseMenuManager.isPaused)
            return;

        Vector3 mouseWorldPos = Camera.main.ScreenToWorldPoint(Input.mousePosition);

        if (mouseWorldPos.x < transform.position.x)
        {
            spriteRenderer.flipX = true;

            // Optional: flip firePoint’s local x to match
            if (firePoint != null)
                firePoint.localPosition = new Vector3(-Mathf.Abs(firePoint.localPosition.x), firePoint.localPosition.y, firePoint.localPosition.z);
        }
        else
        {
            spriteRenderer.flipX = false;

            if (firePoint != null)
                firePoint.localPosition = new Vector3(Mathf.Abs(firePoint.localPosition.x), firePoint.localPosition.y, firePoint.localPosition.z);
        }
    }

}
