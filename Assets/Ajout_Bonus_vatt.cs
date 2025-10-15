using UnityEditor.PackageManager.Requests;
using UnityEngine;

public class Ajout_Bonus_vatt : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if(transform.position.z >= -55)
        {
            if (transform.position.z <= -52)
            {
                Destroy(gameObject);
            }
            transform.Translate(Vector3.back * Time.deltaTime * 4);


        }
    }

    void OnCollisionEnter(Collision collision)
    {        
        if(collision.gameObject.name == "Arme")
        {
            //Debug.Log("collision avec le joueur");
            if (collision.gameObject.GetComponent<Tir>().frequence > 0.03125f)
            {
                collision.gameObject.GetComponent<Tir>().frequence *= 0.5f;
            }
        }
        
    }

}
