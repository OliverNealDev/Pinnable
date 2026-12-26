using System.Collections;
using System.Collections.Generic;
using System.Linq.Expressions;
using UnityEngine;

public class PupilScript : MonoBehaviour
{
    int DefaultMarblesRedeemed;
    int GoldMarblesRedeemed;
    int RedMarblesRedeemed;

    float RandomFactor;

    private string CurrentBehaviour;
    private int InsanityDirection;

    private Vector2 PupilTargetVelocity;
    private float InsaneTimer;

    private Camera cam;

    // Start is called before the first frame update
    void Start()
    {
        DefaultMarblesRedeemed = 0;
        GoldMarblesRedeemed = 0;
        RedMarblesRedeemed = 0;

        RandomFactor = 0;

        GetComponent<Transform>().localScale = new Vector3(1, 1, 1);
        GetComponent<SpriteRenderer>().color = Color.white;

        CurrentBehaviour = "LookAtCursor";

        cam = Camera.main;
    }

    // Update is called once per frame
    void Update()
    {
        if (Main.main.DefaultMarblesCollected > DefaultMarblesRedeemed)
        {
            RandomFactor = Random.Range(-1f, 1f);

            DefaultMarblesRedeemed += Main.main.DefaultMarblesCollected - DefaultMarblesRedeemed;
        }

        if (Main.main.GoldMarblesCollected > GoldMarblesRedeemed)
        {
            RandomFactor = Random.Range(-1f, 1f);

            GoldMarblesRedeemed += Main.main.GoldMarblesCollected - GoldMarblesRedeemed;
        }

        if (Main.main.RedMarblesCollected > RedMarblesRedeemed)
        {
            RandomFactor = Random.Range(-1f, 1f);

            RedMarblesRedeemed += Main.main.RedMarblesCollected - RedMarblesRedeemed;
        }

        if (PlayerController.playercontroller.PlayerHealth == 1) // Sets behaviour to insane if health is 1
        {
            if (CurrentBehaviour != "Insane")
            {
                CurrentBehaviour = "Insane";
                transform.localScale = new Vector2(0.75f, 0.75f);
            }
        }

        switch(CurrentBehaviour)
        {
            case "LookAtCursor":

                PupilTargetVelocity = (Vector3)Aim.Point - transform.position;

                if (PupilTargetVelocity.x < -0.5f)
                {
                    PupilTargetVelocity = new Vector2(-0.5f, PupilTargetVelocity.y); // Prevents pupil from straying too far LEFT
                }
                else if (PupilTargetVelocity.x > 0.5f)
                {
                    PupilTargetVelocity = new Vector2(0.5f, PupilTargetVelocity.y); // Prevents pupil from straying too far RIGHT
                }

                if (PupilTargetVelocity.y < -0.5f)
                {
                    PupilTargetVelocity = new Vector2(PupilTargetVelocity.x, -0.5f); // Prevents pupil from straying too far UP
                }
                else if (PupilTargetVelocity.y > 0.5f)
                {
                    PupilTargetVelocity = new Vector2(PupilTargetVelocity.x, 0.5f); // Prevents pupil from straying too far DOWN
                }

                GetComponent<Rigidbody2D>().linearVelocity = PupilTargetVelocity; // Teleports pupil to calculated location

                break;
            case "Insane":

                InsaneTimer += Time.deltaTime;
                if (InsaneTimer > 0.2f)
                {
                    InsaneTimer = 0;
                    InsanityDirection = Random.Range(1, 5);
                    switch (InsanityDirection)
                    {
                        case 1:
                            GetComponent<Rigidbody2D>().linearVelocity = new Vector2(-2, 0);
                            break;
                        case 2:
                            GetComponent<Rigidbody2D>().linearVelocity = new Vector2(2, 0);
                            break;
                        case 3:
                            GetComponent<Rigidbody2D>().linearVelocity = new Vector2(0, -2);
                            break;
                        case 4:
                            GetComponent<Rigidbody2D>().linearVelocity = new Vector2(0, 2);
                            break;
                    }
                }

                break;
        }
    }
}
