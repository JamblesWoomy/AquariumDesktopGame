using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class TooltipPlayerMessage : MonoBehaviour
{
    public string message;
    public static TooltipManager _instance;
    private float timer = 4;
    private bool TooltipActive = false;

    public void SummonTooltip()
    {
        TooltipManager._instance.SetAndShowToolTip(message);
        TooltipActive = true;
        while (TooltipActive)
        {
            timer -= Time.deltaTime;
            if (timer < 0)
            {
                TooltipManager._instance.HideToolTip();
                timer = 4;
                TooltipActive = false;
            }
        }
    }
}