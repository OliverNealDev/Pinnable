using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EyeScript : MonoBehaviour
{
    //private Animator anim;
    public bool Damaged;
    public float DamagedTime;
    public bool DamageTriggered;

    public static EyeScript script;
    // Start is called before the first frame update
    void Start()
    {
        script = this;

        DamagedTime = 0;
        DamageTriggered = false;

        Damaged = false;
    }

    // Update is called once per frame
    void Update()
    {

        if (Main.main.RESTART)
        {
            Damaged = false;
        }

        if (Damaged)
        {
            if (!DamageTriggered)
            {
                GetComponent<SpriteRenderer>().color = Color.red;
                DamageTriggered = true;
            }

            DamagedTime += Time.deltaTime;
            if (DamagedTime >= 0.4f)
            {
                GetComponent<SpriteRenderer>().color = Color.white;
                DamagedTime = 0;
                Damaged = false;
                DamageTriggered = false;
            }
        }
    }
}
