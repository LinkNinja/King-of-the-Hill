using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
public class UIAudio : MonoBehaviour , IPointerEnterHandler, IPointerClickHandler
{


    public void OnPointerEnter(PointerEventData eventData)
    {

        AudioManager.Instance.PlaySFX(AudioManager.Instance.uiHoverSFX);
    }


    public void OnPointerClick(PointerEventData eventData)
    {

        AudioManager.Instance.PlaySFX(AudioManager.Instance.uiClickSFX);
    }

}
