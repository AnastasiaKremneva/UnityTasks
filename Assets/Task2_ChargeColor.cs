using UnityEngine;

public class Task2_ChargeColor : MonoBehaviour
{
    public Renderer indicator;

    void Start()
    {
        Color currentColor = GetChargeColor(75);
        indicator.material.color = currentColor;
        Debug.Log("Процент заряда: 75%");
    }

    Color GetChargeColor(int percent)
    {
        if (percent < 50)
        {
            return Color.red;
        }
        else if (percent < 100)
        {
            return Color.yellow;
        }
        else
        {
            return Color.green;
        }
    }
}
