using UnityEngine;
using TMPro;

public class CurrencyHandler : MonoBehaviour
{
    public float shellsCurrency;
    public TextMeshProUGUI shellsCurrencyDisplay;
    public string CurrencySprite;
    // Update is called once per frame
    void Update()
    {
        shellsCurrencyDisplay.text = shellsCurrency.ToString() + CurrencySprite;
    }
}
