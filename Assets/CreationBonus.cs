using Unity.VisualScripting;
using UnityEngine;

public class CreationBonus : MonoBehaviour
{
    [SerializeField] private GameObject buff_vatt;
    [SerializeField] private GameObject buff_datt;

    private float alea;

    private float timer;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (timer <= 0)
        {
            //
            alea = Mathf.Round(Random.Range(0f, 1f));
            Debug.Log($"alea : {alea}");
            if (alea == 0)
            {
                Debug.Log("creation b vatt");
                GameObject mur = Instantiate(buff_vatt, transform.position, transform.rotation);
            }
            else
            {
                Debug.Log("creation b datt");
                GameObject mur = Instantiate(buff_datt, transform.position, transform.rotation);
            }
            
            timer = 40f;
        }
        timer -= Time.deltaTime;
    }
}
