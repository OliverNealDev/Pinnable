using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using Unity.Mathematics;
using UnityEditor;
using UnityEngine;
using UnityEngine.SocialPlatforms.Impl;
using static UnityEngine.GraphicsBuffer;

public class Pin : MonoBehaviour
{
    [SerializeField] private GameObject PinPrefab;

    [SerializeField] private AudioClip HomingFireSFX;
    [SerializeField] private AudioClip ActiveDrillSFX;

    private Animator anim;

    public Sprite HomingPin;
    public Sprite HomingPinActiveStillFrame;

    public Vector3 PlayerCollectionPosition;

    public bool isSpeedChangeAllowed1;
    public bool isSpeedChangeAllowed2;

    private Vector3 PinFixedLocation;
    private float PinScale = 1;
    private string PinType;

    private int DefaultPinWeight; // Weighted variables to decide spawn likelyhoods
    private int RedPinWeight;
    private int HomingPinWeight;
    private int LavaDrillPinWeight;
    private int GoldPinWeight;
    private int RandomWeightInt;
    private int MaxWeight;

    private Stopwatch ScaleTimer = new Stopwatch();
    private float ScaleX;
    private float ScaleY;

    private bool HomingActivated;
    private bool DrillActivated;
    private float DrillActivatedTimer;

    //private Vector2 CollidedMarbleVelocity;

    private int TimesHit = 0;

    private bool Inflate;
    private bool Die;

    [SerializeField] private float RotateFaceStrength;
    [SerializeField] private float HomingSpeed;
    [SerializeField] private float HomingAcceleration;

    [SerializeField] private float DrillFallSpeed;
    [SerializeField] private float DrillAcceleration;
    [SerializeField] private float DrillDetectionTime;
    private bool isLavaDrillDetecting;
    private float DrillDetectionTicker;
    private bool TouchingGround;

    private Quaternion targetRotation;
    private float str;

    private void Start()
    {
        anim = GetComponent<Animator>();

        SetPinType(); // Pins will assign themselves with a "type"

        transform.localScale = new Vector3(0.01f, 0.01f, 0);

        DrillAcceleration = 1;
    }

    private void Update()
    {
        if (transform.localScale.x < 1)
        {
            transform.localScale += new Vector3(1 * Time.deltaTime, 1 * Time.deltaTime, 0);
        }

        if (ScaleTimer.IsRunning && ScaleTimer.ElapsedMilliseconds < 100) // Pin scale animations for responseiveness
        {
            ScaleX = transform.localScale.x;
            ScaleY = transform.localScale.y;

            ScaleX += 1 * Time.deltaTime;
            ScaleY += 1 * Time.deltaTime;

            transform.localScale = new Vector3(ScaleX, ScaleY);

        }
        else if (ScaleTimer.ElapsedMilliseconds >= 250) // End of animation, calibrates size in case it's skewed
        {
            transform.localScale = new Vector3(1, 1);
            ScaleTimer.Reset();
        }

        if (transform.position.y > 1.5 || transform.position.y < 0.5f)
        {
            if (!HomingActivated && !DrillActivated)
            {
                transform.Translate((Main.main.PinSpeed / 10) * Time.deltaTime, 0, 0); // Moves top row of pins to the right unless it's an activated homing pin
            }

            if (transform.position.x >= 11)
            {
                Destroy(gameObject);
            }
        }
        else
        {
            if (!HomingActivated && !DrillActivated)
            {
                transform.Translate(-(Main.main.PinSpeed / 10) * Time.deltaTime, 0, 0); // Moves top row of pins to the left unless it's an activated homing pin
            }
            if (transform.position.x <= -10.5f)
            {
                Destroy(gameObject);
            }
        }

        if (transform.position.y < -6 || transform.position.x < -12 || transform.position.x > 12) // Out of bounds check
        {
            Destroy (gameObject);
        }

        if (HomingActivated == true)
        {
            if (!gameObject.GetComponent<AudioSource>().isPlaying) // Various SFX for the different pin types
            {
                gameObject.GetComponent<AudioSource>().clip = HomingFireSFX;
                gameObject.GetComponent<AudioSource>().volume = 0.075f * DataPersister.script.SFXVolume;
                gameObject.GetComponent<AudioSource>().Play();
            }

            if (transform.position.y > -1)
            {
                anim.SetBool("isActiveHomingRedPin", true);
                transform.right = PlayerController.playercontroller.PlayerPosition - transform.position;
            }
            else
            {
                anim.SetBool("isEndingActiveHomingRedPin", true);
            }

            transform.Translate((HomingAcceleration * HomingSpeed) * Time.deltaTime, 0, 0);
            HomingAcceleration *= 1 + Time.deltaTime;
        }

        if (DrillActivated)
        {
            if (!gameObject.GetComponent<AudioSource>().isPlaying)
            {
                gameObject.GetComponent<AudioSource>().clip = ActiveDrillSFX;
                gameObject.GetComponent<AudioSource>().volume = 0.06f * DataPersister.script.SFXVolume;
                gameObject.GetComponent<AudioSource>().Play();
            }
            anim.SetBool("isLavaDrillActive", true);

            if (transform.position.y > -5f)
            {
                transform.Translate(0, -((DrillFallSpeed / 2f) * DrillAcceleration) * Time.deltaTime, 0, 0);
            }
            else
            {
                transform.Translate(0, -(((DrillFallSpeed / 2f) * DrillAcceleration) * Time.deltaTime) / 30, 0, 0);
            }
            DrillAcceleration *= 1 + (Time.deltaTime * 2);
        }
        else if (!DrillActivated && gameObject.tag == "LavaDrillPin" && Math.Abs(PlayerController.playercontroller.PlayerPosition.x - transform.position.x) < 1)
        {
            anim.SetBool("isLavaDrillNoLongerDetecting", false);
            isLavaDrillDetecting = true;
            anim.SetBool("isLavaDrillDetecting", true);
            DrillDetectionTicker += Time.deltaTime;
            if (DrillDetectionTicker > DrillDetectionTime)
            {
                Instantiate(PinPrefab, new Vector2(transform.position.x, transform.position.y), Quaternion.identity);
                DrillDetectionTicker = 0;
                DrillActivated = true;
                anim.SetBool("isLavaDrillActive", true);
            }
        }

        if (isLavaDrillDetecting && Math.Abs(PlayerController.playercontroller.PlayerPosition.x - transform.position.x) >= 1)
        {
            isLavaDrillDetecting = false;
            anim.SetBool("isLavaDrillNoLongerDetecting", true);
            anim.SetBool("isLavaDrillDetecting", false);
            DrillDetectionTicker = 0;
        }
    }

    private void SetPinType()
    {

        if (PlayerController.playercontroller.TimeAlive > 40) // Minimum time to pass before this pin can begin spawning
        {
            RedPinWeight = 1 + (int)Math.Floor(Main.main.Points / 240f); // Sets the weight (spawn likelyhood), correlating directly with the player's points

            if (Main.main.RedIntroduced == false) // If the pin hasn't been introduced after it's become allowed to spawn, this runs
            {
                RedPinWeight = 999999; // Guarentees the introduction of this pin after the Time Alive exceeds the value
            }
        }
        else
        {
            RedPinWeight = 0;
        }

        if (PlayerController.playercontroller.TimeAlive > 70)
        {
            LavaDrillPinWeight = 1 + (int)Math.Floor(Main.main.Points / 120f);

            if (Main.main.LavaDrillIntroduced == false)
            {
                LavaDrillPinWeight = 999999; // Almost guarentees that this pin spawns after the chosen "TimeAlive" amount to introduce to the player
            }
        }
        else
        {
            LavaDrillPinWeight = 0;
        }

        if (PlayerController.playercontroller.TimeAlive > 100)
        {
            HomingPinWeight = 1 + (int)Math.Floor(Main.main.Points / 80f);

            if (Main.main.HomingPinIntroduced == false)
            {
                HomingPinWeight = 999999; // Almost guarentees that this pin spawns after the chosen "TimeAlive" amount to introduce to the player
            }
        }
        else
        {
            HomingPinWeight = 0;
        }

        if (PlayerController.playercontroller.TimeAlive > 10)
        {
            GoldPinWeight = 1 + (int)Math.Floor(Main.main.Points / 960f);

            if (Main.main.GoldPinIntroduced == false)
            {
                GoldPinWeight = 999999; // Almost guarentees that this pin spawns after the chosen "TimeAlive" amount to introduce to the player
            }
        }
        else
        {
            GoldPinWeight = 0;
        }

        DefaultPinWeight = 50;

        MaxWeight = DefaultPinWeight + RedPinWeight + HomingPinWeight + LavaDrillPinWeight + GoldPinWeight; // Maximum value the randomiser will be allowed to reach to choose pin type

        RandomWeightInt = UnityEngine.Random.Range(0, MaxWeight); // Randomises a number from 0 to the maximum weight value

        if (RandomWeightInt <= DefaultPinWeight) // This chain of if-else's split the random number into categories for which pin type to spawn
        {
            PinType = "DefaultPin";
            gameObject.tag = "DefaultPin";
        }
        else if (RandomWeightInt > DefaultPinWeight && RandomWeightInt < RedPinWeight + DefaultPinWeight)
        {
            PinType = "RedPin";
            gameObject.tag = "RedPin";
            Main.main.RedIntroduced = true;
            anim.SetBool("isRedPin", true);
        }
        else if (RandomWeightInt > RedPinWeight + DefaultPinWeight && RandomWeightInt < HomingPinWeight + RedPinWeight + DefaultPinWeight)
        {
            PinType = "HomingRedPin";
            gameObject.tag = "HomingRedPin";
            Main.main.HomingPinIntroduced = true;
            anim.SetBool("isHomingRedPin", true);
            transform.Translate(0, 0.1f, 0);
        }
        else if (RandomWeightInt > RedPinWeight + DefaultPinWeight + HomingPinWeight && RandomWeightInt < LavaDrillPinWeight + HomingPinWeight + RedPinWeight + DefaultPinWeight)
        {
            PinType = "LavaDrillPin";
            gameObject.tag = "LavaDrillPin";
            Main.main.LavaDrillIntroduced = true;
            anim.SetBool("isLavaDrillInactive", true);
        }
        else if (RandomWeightInt > (MaxWeight - GoldPinWeight))
        {
            PinType = "GoldPin";
            gameObject.tag = "GoldPin";
            Main.main.GoldPinIntroduced = true;
            anim.SetBool("isGoldPin", true);
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)           // Executes on initial collision between marble and pin
    {
        if (collision.gameObject.name == "Marble(Clone)" && gameObject.tag == "HomingRedPin" && !HomingActivated) // Being bumped with a marble will trigger the homing sequence of a homing pin
        {
            transform.Translate(0, -0.1f, 0);
            Instantiate(PinPrefab, new Vector2(transform.position.x, transform.position.y), Quaternion.identity);
            HomingActivated = true;
        }
        else if (collision.gameObject.name == "Marble(Clone)" && gameObject.tag == "LavaDrillPin" && !DrillActivated) // Being bumped with a marble will trigger the drilling sequence of a drill pin
        {
            Instantiate(PinPrefab, new Vector2(transform.position.x, transform.position.y), Quaternion.identity);
            DrillActivated = true;
        }

        if (collision.gameObject.name == "HullCollision") // Homing Pin damages player and kills itself on collision with it
        {
            Destroy(gameObject);
            PlayerController.playercontroller.PlayerHealth -= 1;
        }

        if (collision.gameObject.name == "Ground" && gameObject.tag != "LavaDrillPin") // Drill needs to be alive to drill through the ground hence the exclusion
        {
            Destroy(gameObject);
        }
        else if (collision.gameObject.name == "Ground" && gameObject.tag == "LavaDrillPin") // Drill slows down to simulate "drilling" through the ground
        {
            TouchingGround = true;
            UnityEngine.Debug.Log("Touching ground drill");
        }
    }
    private void OnCollisionStay2D(Collision2D collision)            // Executes if Marble is still in contact with pin after 1 frame
    {

    }

    private void OnCollisionExit2D(Collision2D collision)            // Executes after collision between marble and pin
    {
        if (collision.gameObject.name == "Marble(Clone)")
        {
            if (gameObject.tag != "DefaultPin") // Plays a small inflate animation if not a default pin to represent an interaction executing
            {
                ScaleTimer.Start();
                Inflate = true;
            }
        }
    }
}
