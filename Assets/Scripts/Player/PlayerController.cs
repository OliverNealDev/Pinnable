using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UIElements;

public class PlayerController : MonoBehaviour
{
    public static PlayerController playercontroller; // Allows other scripts to access this one

    public AudioClip CollectSFX;
    public AudioClip HurtSFX;
    public AudioClip GoldCollectSFX;

    public float PlayerSpeed; // Player variables
    public float PlayerAccCap;
    private string PlayerMovementDirection;
    private float DistanceToCursor;

    private float PlayerAcc;
    public float PlayerJumpForce;
    public int PlayerHealth;

    private float RandomFactor;

    public float TimeAlive; // Counts seconds alive
    public float TimeAlivePointRedeemer; // Ticks each second as a point

    public string PlayerDirection;
    private float IdleTimer;
    public float MovingTimer;

    public Vector3 PlayerPosition;
    public Quaternion PlayerRotation;
    public Vector3 PreviousPlayerPosition;

    public Vector3 PlayerPositionAtStartOfDirection;

    private float MovementSinceLastFrame;

    private Vector3 PreviousPlayerPositonLocal;

    private float DontTurnTimer;

    private Camera cam;

    // Start is called before the first frame update
    void Start()
    {
        TimeAlive = 0;
        playercontroller = this;

        PlayerSpeed = 20;
        PlayerAcc = 2;
        PlayerJumpForce = 5;
        PlayerHealth = 3;

        PreviousPlayerPosition = new Vector3(0, -4.5f, 0);
        IdleTimer = 0;
        MovingTimer = 0;

        DontTurnTimer = 0;

        cam  = Camera.main;
        

    }

    // Update is called once per frame
    void Update()
    {

        if (PlayerHealth < 1)
        {
            transform.position = new Vector3(0, -14.35f, 0);
        }

        if (PlayerHealth > 0) // Player must be alive for code to run
        {
            TimeAlive += Time.deltaTime;
            TimeAlivePointRedeemer += Time.deltaTime;
            if (TimeAlivePointRedeemer >= 1 && PlayerHealth > 0)
            {
                Main.main.Points += 5;
                TimeAlivePointRedeemer = 0;
            }

            DistanceToCursor = Mathf.Abs(cam.ScreenToWorldPoint(Input.mousePosition).x - transform.position.x);
            if (DistanceToCursor < 0.5f) // Prevents player from slowing down too much when close to cursor
            {
                DistanceToCursor = 0.5f;
            }

            cam.ScreenToWorldPoint(Input.mousePosition);
            if (cam.ScreenToWorldPoint(Input.mousePosition).x < transform.position.x - 0.1f)
            {
                if (PlayerMovementDirection != "Left")
                {
                    PlayerMovementDirection = "Left";
                    PlayerAcc = 0;
                }
                transform.Translate(-(PlayerSpeed * DistanceToCursor) * Time.deltaTime, 0, 0);
                if (PlayerAcc < PlayerAccCap)
                {
                    PlayerAcc += Time.deltaTime;
                }
            }
            else if (cam.ScreenToWorldPoint(Input.mousePosition).x > transform.position.x + 0.1f)
            {
                if (PlayerMovementDirection == "Right")
                {
                    PlayerMovementDirection = "Right";
                    PlayerAcc = 0;
                }
                transform.Translate((PlayerSpeed * DistanceToCursor) * Time.deltaTime, 0, 0);
                if (PlayerAcc < PlayerAccCap)
                {
                    PlayerAcc += Time.deltaTime;
                }
            }
            else
            {
                PlayerMovementDirection = "Idle";
                PlayerAcc = 0;
            }

            if (transform.position.x < -9.5f)
            {
                transform.position = new Vector2(-9.5f, transform.position.y);
            }
            else if (transform.position.x > 9.5f)
            {
                transform.position = new Vector2(9.5f, transform.position.y);
            }

            if (PreviousPlayerPosition.x < transform.position.x)
            {
                if (PlayerDirection != "Right")
                {
                    PlayerPositionAtStartOfDirection = transform.position;
                    IdleTimer = 0;
                    PlayerDirection = "Right";
                }
                MovingTimer += Time.deltaTime;
            }
            else if (PreviousPlayerPosition.x > transform.position.x)
            {   
                if (PlayerDirection != "Left")
                {
                    PlayerPositionAtStartOfDirection = transform.position;
                    IdleTimer = 0;
                    PlayerDirection = "Left";
                }
                MovingTimer += Time.deltaTime;
            }
            else
            {
                IdleTimer += Time.deltaTime;
                if (IdleTimer > 0.1)
                {
                    PlayerDirection = "Idle";
                    MovingTimer = 0;
                }
            }

            MovementSinceLastFrame = transform.position.x - PreviousPlayerPositonLocal.x; // Used to calculate sway amount per-frame

            if (PlayerController.playercontroller.PlayerDirection == "Left") // Sway right if moving left
            {
                if (transform.rotation.z > -0.3 && transform.rotation.z < 0.3)
                {
                    transform.Rotate(0, 0, (MovementSinceLastFrame * Time.deltaTime) * 1000);
                }
                else if (transform.rotation.z < -0.3f)
                {
                    transform.Rotate(0, 0, 0.3f); // Prevents player from over-rotating
                }
                else
                {
                    transform.Rotate(0, 0, -0.3f); // Prevents player from over-rotating
                }
            }
            else if (PlayerController.playercontroller.PlayerDirection == "Right") // Sway left if moving right
            {
                if (transform.rotation.z < 0.3 && transform.rotation.z > -0.3)
                {
                    transform.Rotate(0, 0, (MovementSinceLastFrame * Time.deltaTime) * 1000);
                }
                else if (transform.rotation.z < -0.3f)
                {
                    transform.Rotate(0, 0, 0.3f); // Prevents player from over-rotating
                }
                else
                {
                    transform.Rotate(0, 0, -0.3f); // Prevents player from over-rotating
                }
            }
            else // Else: Return player to normal rotation
            {
                if (transform.rotation.z < -0.01)
                {
                    transform.Rotate(0, 0, (200 * Time.deltaTime));
                }
                else if (transform.rotation.z > 0.01)
                {
                    transform.Rotate(0, 0, -(200 * Time.deltaTime));
                }
                else
                {
                    transform.rotation = Quaternion.identity;
                }
            }

            transform.position = new Vector3(transform.position.x, -4.5f - System.Math.Abs(transform.rotation.z / 4), 0);

            DontTurnTimer += Time.deltaTime;
            if (DontTurnTimer < 1f)
            {
                transform.rotation = Quaternion.identity; // Prevents robot from instantly over-rotating to the cursor when the scene starts
            }

            PlayerRotation = transform.rotation;
            PreviousPlayerPositonLocal = transform.position;

            PreviousPlayerPosition = transform.position; // Saves position to calculate speed for swaying effect
        }

        if (transform.position.x < -10) // Prevents player from leaving the screen
        {
            transform.position = new Vector2(-10, transform.position.y);
        }
        else if (transform.position.x > 10)
        {
            transform.position = new Vector2(10, transform.position.y);
        }
        

        PlayerPosition = new Vector3(transform.position.x, transform.position.y, transform.position.z); // Used by the cannon to track it

        
    }

    private void OnCollisionEnter2D(Collision2D collision)           // Executes on initial collision between marble and pin
    {
        if (collision.gameObject.tag == "DefaultMarble")
        {
            RandomFactor = Random.Range(-0.25f, 0.25f);
            gameObject.GetComponent<AudioSource>().clip = CollectSFX;
            gameObject.GetComponent<AudioSource>().volume = 0.6f * DataPersister.script.SFXVolume;
            gameObject.GetComponent<AudioSource>().Play();

        }
        else if (collision.gameObject.tag == "RedMarble")
        {
            RandomFactor = Random.Range(-0.25f, 0.25f);
            gameObject.GetComponent<AudioSource>().clip = HurtSFX;
            gameObject.GetComponent<AudioSource>().volume = 0.1f * DataPersister.script.SFXVolume;
            gameObject.GetComponent<AudioSource>().Play();

        }
        else if (collision.gameObject.tag == "GoldMarble")
        {
            RandomFactor = Random.Range(0.5f, 1f);
            gameObject.GetComponent<AudioSource>().clip = GoldCollectSFX;
            gameObject.GetComponent<AudioSource>().volume = 0.1f * DataPersister.script.SFXVolume;
            gameObject.GetComponent<AudioSource>().Play();

        }



    }
}
