using System.Collections;
using UnityEngine;

public class Apparition : MonoBehaviour
{

    [SerializeField] private Transform port;
    [SerializeField] private GameObject ennemi;
    [SerializeField] private GameObject boss;
    public GameObject cible_gate;
    private float timer_ennemi_base = 0f;
    private float timer_ennemi_boss = 30f;
    private float vague = 1;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (timer_ennemi_base <= 0)
        {
            //StartCoroutine(creationEnemy());
            //Debug.Log("Creation ennemi de base");
            GameObject enemy = Instantiate(ennemi, port.transform.position, port.transform.rotation);
            enemy.GetComponent<Aggro>().cible = cible_gate;
            enemy.GetComponent<SystemeDeSante>().vieMax *= vague;
            timer_ennemi_base = 5f;
        }

        if (timer_ennemi_boss <= 0)
        {
            //Debug.Log("Creation ennemi boss");
            GameObject bossEnemy = Instantiate(boss, port.transform.position, port.transform.rotation);
            bossEnemy.GetComponent<Aggro>().cible = cible_gate;
            bossEnemy.GetComponent<SystemeDeSante>().vieMax *= vague;
            timer_ennemi_boss = 30f;
            vague += 1;
        }

        timer_ennemi_base -= Time.deltaTime;
        timer_ennemi_boss -= Time.deltaTime;


    }
    
}
