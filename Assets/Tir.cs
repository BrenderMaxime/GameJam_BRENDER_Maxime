using UnityEngine;
using System.Collections;

public class Tir : MonoBehaviour
{

    public float frequence = 2f;
    public GameObject projectile;
    public Transform Emmeteur;
    private float timer = 0f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        if (timer <= 0)
        {
            StartCoroutine(Tirer());
            timer = frequence;
        }
        else
        {
            timer = timer - Time.deltaTime;
        }
    }
    IEnumerator Tirer()
    {
        GameObject bullet = Instantiate(projectile, Emmeteur.transform.position, Emmeteur.transform.rotation);
        bullet.transform.GetComponent<Rigidbody>().AddForce(2f * Emmeteur.transform.forward, ForceMode.Impulse);
        yield return new WaitForSeconds(frequence);
    }

}
