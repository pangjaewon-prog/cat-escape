using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class playecontroller : MonoBehaviour
{
    float speed = 0.27f;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    public void LButtonDown()
    {
        transform.Translate(-speed*3, 0, 0);
    }

    public void RButtonDown()
    {
        transform.Translate(speed*3, 0, 0);
    }
    //Update is called once per frame
    /*void Update()
    {
        if (Input.GetKey((KeyCode)97))
        {
            transform.Translate(-speed, 0, 0);
        }
        if (Input.GetKey(KeyCode.D))

        {
            transform.Translate(speed, 0, 0);
        }
    }*/
}
