using UnityEngine;

public class Touche : MonoBehaviour
{
    public float degats = 2f;

    


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
    
    }

    // Update is called once per frame
    void Update()
    {

    }

 
    private void OnCollisionEnter(Collision collis)
    {
        SystemeDeSante syssante = collis.gameObject.GetComponent<SystemeDeSante>();
        if (syssante != null)
        {
            Debug.Log("touché");
            syssante.TakeDamage(degats);
        }
        Destroy(gameObject);

    }
}
