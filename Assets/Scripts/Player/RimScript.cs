using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RimScript : MonoBehaviour
{
    public AudioClip RimShotSFX;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.name == "Marble(Clone)")
        {
            gameObject.GetComponent<AudioSource>().clip = RimShotSFX;
            gameObject.GetComponent<AudioSource>().volume = 0.05f;
            gameObject.GetComponent<AudioSource>().Play();
        }
    }
}
