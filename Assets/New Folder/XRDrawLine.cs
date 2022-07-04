using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class XRDrawLine : MonoBehaviour
{
    private LineRenderer drawLine;

    // Start is called before the first frame update
    void Start()
    {
        if(this.gameObject.GetComponent<LineRenderer>() == null)
		{
            drawLine = this.gameObject.AddComponent<LineRenderer>();


        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
