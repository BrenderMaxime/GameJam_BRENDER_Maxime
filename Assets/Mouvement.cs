using UnityEngine;

public class Mouvement : MonoBehaviour
{

    private Rigidbody rb;
    public float speed = 7f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody>();
        
    }

    // Update is called once per frame
    void Update()
    {

        if (Input.GetKey(KeyCode.RightArrow))
        {
            if(transform.position.x < 9.5f)
            {
                transform.Translate(Vector3.right * speed * Time.deltaTime);
            }
            
        }

        if(Input.GetKey(KeyCode.LeftArrow))
        {
            if(transform.position.x > -9.5f)
            {
                transform.Translate(Vector3.left * speed * Time.deltaTime);
            }
            
        }
    }
    

}
