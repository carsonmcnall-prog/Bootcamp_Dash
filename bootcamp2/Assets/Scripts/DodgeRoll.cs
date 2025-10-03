using System.Collections;
using UnityEngine;
using UnityEngine.Rendering;

public class DodgeRoll : MonoBehaviour
{

    private Movement2D move;
    bool Roll = false;
    public int cooldowntime = 3;
    [SerializeField] float boost = 30f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
           move = GetComponent<Movement2D>();
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Mouse1))
        {
            Debug.Log("rightClick");

           if(!Roll)
            {
                Debug.Log("rollisfalse");
                Roll = true;
                Dodge();
            }

        }
    }
    void Dodge()
    {
    move.Doddger(boost);
        StartCoroutine(Cooldown());
    }

    IEnumerator Cooldown()
    {
   
        yield return new WaitForSeconds(.1f);

        float Sd = boost - (boost * 2);

        move.Doddger(Sd);
        Debug.Log("courutinestarted");

        yield return new WaitForSeconds(cooldowntime);

        Roll = false;
    }


}
