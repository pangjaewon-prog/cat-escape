using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class bluepower : MonoBehaviour
{
    Rigidbody2D rigid2D;
    float jumpForce = 1360.0f;
    // Start is called before the first frame update
    void Start()
    {

        this.rigid2D = GetComponent<Rigidbody2D>();
        this.rigid2D.AddForce(transform.right * this.jumpForce);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
