using UnityEngine;

public class Death : MonoBehaviour
{
    public SystemeDeSante syssante;

    private void udied()
    {
        var rb = GetComponent<Rigidbody>();
        var col = GetComponent<Collider>();
        col.enabled = false;
        if (rb != null)
        {
            rb.isKinematic = false;
            rb.constraints = RigidbodyConstraints.None;
            //Debug.Log("Ennemi mort");
        }
        Destroy(gameObject, 2f);
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if(syssante != null && syssante.isDead)
        {
            udied();
        }
    }
}
