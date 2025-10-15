using UnityEngine;

public class SystemeDeSante : MonoBehaviour
{

    private float vieActuelle ;
    [SerializeField] public float vieMax = 100f;

    public event System.Action<float> OnChangeDeSante;

    public float VieMax
    {
        get { return vieMax; }
    }

    public float VieActuelle
    {
        get { return vieActuelle; }
    }

    public bool isDead
    {
        get { return vieActuelle <= 0; }
    }


    public void TakeDamage(float deg)
    {
        if (isDead) return;
        vieActuelle = Mathf.Clamp(vieActuelle - deg, 0f, vieMax);
        Debug.Log($"ennemi prend {deg} degats, il lui reste {vieActuelle} pv");

        if (OnChangeDeSante != null)
        {
            OnChangeDeSante(Obtenir_Sante_normalisee());
        }
    }
    
    public float Obtenir_Sante_normalisee()
    {
        return vieActuelle / vieMax;
    }



    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        vieActuelle = vieMax;

        if(OnChangeDeSante != null)
        {
            OnChangeDeSante(Obtenir_Sante_normalisee());
        }
    }

    // Update is called once per frame
    void Update()
    {

    }





}
