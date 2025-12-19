using UnityEngine;
using UnityEngine.UI;

public class ProgressBar : MonoBehaviour
{
    public Slider slider;
    public Image fillImage;

    public void SetProgress(float progress)
    {
        if (slider != null)
            slider.gameObject.SetActive(true);
            slider.value = Mathf.Clamp01(progress);
    }
}