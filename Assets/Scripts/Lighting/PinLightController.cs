using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PinLightController : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (transform.parent.tag == "DefaultPin") // Figures out parent tag and changes colour appropriately
        {
            GetComponent<Light>().color = Color.white;
        }
        else if (transform.parent.tag == "RedPin")
        {
            GetComponent<Light>().color = Color.red;
        }
        else if (transform.parent.tag == "GreenPin")
        {
            GetComponent<Light>().color = Color.green;
        }
        else if (transform.parent.tag == "BluePin")
        {
            GetComponent<Light>().color = Color.blue;
        }
    }
}
