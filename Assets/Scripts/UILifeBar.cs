using UnityEngine;
using UnityEngine.UI;

public class UILifeBar : MonoBehaviour
{
    private Image _barLife;

    private void Awake()
    {
        _barLife = GetComponent<Image>();
    }

    public void SetLifeBar(float lifeNormalized)
    {
        _barLife.fillAmount = lifeNormalized;
    }
}
