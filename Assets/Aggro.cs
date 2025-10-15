using UnityEngine;

public class Aggro : MonoBehaviour
{

    public GameObject cible;
    private Rigidbody rb;
    public float speed;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    // Update is called once per frame
    void Update()
    {
        if (cible == null) return;
        float coord_z_cible = cible.transform.position.z;
        if (rb.position.z > coord_z_cible)
        {
            rb.transform.Translate(-Vector3.forward * speed * Time.deltaTime);
        }
        
        if(rb.position.z <= coord_z_cible )
        {
            Debug.Log("Le joueur a perdu, des ennemis sont arrivés jusqu'à lui");
            Time.timeScale = 0;
        }
        
        
    }
}
