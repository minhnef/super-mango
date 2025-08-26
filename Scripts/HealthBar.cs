using System;
using UnityEngine;
using UnityEngine.UI;

public class HealthBar : MonoBehaviour
{
    public Image image;

    public void HPUpdate(float maxHP, float recentHP)
    {
        image.fillAmount = recentHP/maxHP;
    }
}
