using UnityEngine;
using UnityEngine.UI;

public class BarreDeSante : MonoBehaviour
{

    [SerializeField] private Slider Slidersante;
    [SerializeField] private SystemeDeSante syssante;
    [SerializeField] private float vitesseChang = 5f;
    private float pourcentageRempli = 1f;

    private void ChangerSlider(float pourcentVie)
    {
        pourcentageRempli = Mathf.Clamp01(pourcentVie);
        UpdateFillColor(pourcentVie);
    }

    private void UpdateFillColor(float pourcentVie)
    {
        if(Slidersante.fillRect != null)
        {
            var fillImage = Slidersante.fillRect.GetComponent<Image>();
            if(fillImage != null)
            {
                fillImage.color = Color.Lerp(Color.red, Color.green, pourcentVie);
            }
        }
    }


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (Slidersante == null || syssante == null) return;

        Slidersante.minValue = 0f;
        Slidersante.maxValue = 1f;
        Slidersante.value = 1f;

        float VieInitial = syssante.Obtenir_Sante_normalisee();
        pourcentageRempli = Mathf.Clamp01(VieInitial);
        UpdateFillColor(VieInitial);

        syssante.OnChangeDeSante += ChangerSlider;

    }

    // Update is called once per frame
    void Update()
    {
        Slidersante.value = Mathf.Lerp(Slidersante.value, pourcentageRempli, Time.deltaTime * vitesseChang);   
    }
}
