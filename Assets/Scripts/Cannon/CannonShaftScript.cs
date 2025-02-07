using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CannonShaftScript : MonoBehaviour
{
    [SerializeField] private float ShrinkAmount;
    [SerializeField] private float RecoverSpeed;

    private bool CannonTriggered;

    public bool MarbleLaunched;

    public static CannonShaftScript script;

    private float AnimationDelay;

    // Start is called before the first frame update
    void Start()
    {
        script = this;
    }

    // Update is called once per frame
    void Update()
    {
        transform.right = PlayerController.playercontroller.PlayerPosition - transform.position;

        if (MarbleLaunched && !CannonTriggered) // Animates the "pullback" when shooting
        {
            AnimationDelay += Time.deltaTime;
            if (AnimationDelay >= 0.15f)
            {
                MarbleLaunched = false;
                CannonTriggered = true;
                transform.localScale = new Vector2(ShrinkAmount, 1);
                AnimationDelay = 0;
            }
        }

        if (CannonTriggered)
        {
            transform.localScale += new Vector3(RecoverSpeed * Time.deltaTime, 0, 0);
            if (transform.localScale.x >= 1)
            {
                transform.localScale = Vector3.one;
                CannonTriggered = false;
            }
        }
    }
}
