using JetBrains.Annotations;
using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SocialPlatforms.Impl;
using UnityEngine.UIElements;

public class MarbleScript : MonoBehaviour
{
    private Animator anim;

    public PhysicsMaterial2D Ball;

    [SerializeField] private AudioClip IgnitedSFX;
    [SerializeField] private AudioClip GoldenedSFX;
    [SerializeField] private AudioClip CannonShotSFX;

    public static MarbleScript marblescript;
    private float MarbleX;
    private float MarbleY;
    private float MarbleXccel;
    private string MarbleDirection;

    private float MarbleRandomTranslate;
    private Vector2 MarbleShootLocation;
    private Vector2 MarbleVelocity;
    private bool HaveIBeenLaunched;

    private float ColorTimer;
    private int ColorPicker;

    // Start is called before the first frame update
    void Start()
    {
        anim = GetComponent<Animator>();

        HaveIBeenLaunched = false;

        gameObject.tag = "DefaultMarble";
        GetComponent<SpriteRenderer>().color = Color.white;
        transform.localScale = new Vector3(1, 1);
        GetComponent<Rigidbody2D>().mass = 1;

        transform.position = new Vector2(CannonScript.cannonscript.CannonX, 5.62f);
        GetComponent<Rigidbody2D>().rotation = 0;
        transform.rotation = Quaternion.identity;
        GetComponent<Rigidbody2D>().bodyType = RigidbodyType2D.Static;

        marblescript = this;

        MarbleXccel = 0.2f;

        ColorTimer = 0.21f;
    }

    // Update is called once per frame
    void Update()
    {
        MarbleVelocity = GetComponent<Rigidbody2D>().velocity;

        MarbleX = transform.position.x;
        MarbleY = transform.position.y;

        if (HaveIBeenLaunched == false)
        {
            transform.position = new Vector2(CannonScript.cannonscript.CannonX, 5.6f);
        }
        if (MarbleX < -10.11f || MarbleX > 10.11f || MarbleY < -7.72f || MarbleY > 6.72f)
        {
            if (gameObject.tag == "DefaultMarble" && MarbleY < -7.72f)
            {
                Main.main.ComboBroken = true;
            }

            Destroy(gameObject);
        }
        if (CannonScript.cannonscript.CannonCooldown * 1000 >= CannonScript.cannonscript.FireRate && HaveIBeenLaunched == false)
        {
            CannonShaftScript.script.MarbleLaunched = true;
            HaveIBeenLaunched = true;
            CannonScript.cannonscript.CannonPatience = CannonScript.cannonscript.CannonMaxPatience;

            GetComponent<Rigidbody2D>().bodyType = RigidbodyType2D.Dynamic;
            GetComponent<Rigidbody2D>().simulated = true;

            GetComponent<Rigidbody2D>().velocity = new Vector2((PlayerController.playercontroller.PlayerPosition.x / 1.5f), -5.5f);

            gameObject.GetComponent<AudioSource>().clip = CannonShotSFX;
            gameObject.GetComponent<AudioSource>().volume = 0.04f * DataPersister.script.SFXVolume;
            gameObject.GetComponent<AudioSource>().Play();

            CannonLoaderScript.cannonloaderscript.CannonLoaded = false;
            CannonScript.cannonscript.CannonCooldown = 0;
        }

        if (gameObject.tag == "RedMarble")
        {
            anim.SetBool("isRedMarble", true);
            gameObject.transform.GetChild(0).gameObject.SetActive(true);
            ColorTimer += Time.deltaTime;
            if (ColorTimer > 0.2f)
            {
                ColorTimer = 0;
                gameObject.transform.GetChild(0).GetComponent<SpriteRenderer>().color = new Color(255, 0, 0, (UnityEngine.Random.Range(5, 21) / 100f)); // Frequently adjusts the "light" to look more convincing and noticeable
            }
        }
        if (gameObject.tag == "GoldMarble")
        {
            anim.SetBool("isGoldMarble", true);
            gameObject.transform.GetChild(0).gameObject.SetActive(true);
            ColorTimer += Time.deltaTime;
            if (ColorTimer > 0.2f)
            {
                ColorTimer = 0;
                gameObject.transform.GetChild(0).GetComponent<SpriteRenderer>().color = new Color(255, 215, 0, (UnityEngine.Random.Range(5, 21) / 100f)); // Frequently adjusts the "light" to look more convincing and noticeable
            }
        }

        transform.rotation = Quaternion.identity;
    }

    private void OnCollisionEnter2D(Collision2D collision)            // Executes after collision between marble and pin
    {
        if (gameObject.tag == "DefaultMarble")
        {
            if (collision.gameObject.name == "Player")
            {
                Main.main.Points += 5;
                if (CollectableSpawnerScript.collectablespawnerscript.isPacManActive) // Doubles the score if Double Points is active
                {
                    Main.main.Points += 5;
                }
                Main.main.DefaultMarblesCollected++;
                Destroy(gameObject);
            }
            if (collision.gameObject.tag == "RedPin")
            {
                gameObject.tag = "RedMarble";
                PlayIgnited();
            }
            if (collision.gameObject.tag == "GoldPin")
            {
                gameObject.tag = "GoldMarble";
                GetComponent<Rigidbody2D>().mass = 0.5f;
                PlayGoldened();
            }
        }


        else if (gameObject.tag == "RedMarble")
        {
            if (collision.gameObject.name == "Player")
            {
                PlayerController.playercontroller.PlayerHealth -= 1;
                Main.main.RedMarblesCollected++;
                EyeScript.script.Damaged = true;
                Destroy(gameObject);
            }
            if (collision.gameObject.tag == "GoldPin")
            {
                gameObject.tag = "GoldMarble";
                GetComponent<Rigidbody2D>().mass = 0.5f;
                PlayGoldened();
            }
        }


        else if (gameObject.tag == "GoldMarble")
        {
            if (collision.gameObject.name == "Player")
            {
                Main.main.Points += 25;
                if (CollectableSpawnerScript.collectablespawnerscript.isPacManActive) // Doubles the score if Double Points is active
                {
                    Main.main.Points += 25;
                }
                Main.main.GoldMarblesCollected++;
                Destroy(gameObject);
            }
        }

        // END OF PIN COLLISION END OF PIN COLLISION END OF PIN COLLISION END OF PIN COLLISION END OF PIN COLLISION END OF PIN COLLISION




        if (collision.gameObject.name == "Ground")
        {
            if (gameObject.tag == "DefaultMarble" || gameObject.tag == "GoldMarble")
            {
                Main.main.ComboBroken = true;
            }

            // Break animation
            Destroy(gameObject);
        }
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.name == "HullCollision")
        {
            GetComponent<Rigidbody2D>().velocity *= 1.25f;
        }
    }

    private void PlayIgnited() // Plays the ignited sound effect
    {
        gameObject.GetComponent<AudioSource>().clip = IgnitedSFX;
        gameObject.GetComponent<AudioSource>().volume = 0.1f * DataPersister.script.SFXVolume;
        gameObject.GetComponent<AudioSource>().Play();
    }

    private void PlayGoldened() // Plays the gold chime sound effect
    {
        gameObject.GetComponent<AudioSource>().clip = GoldenedSFX;
        gameObject.GetComponent<AudioSource>().volume = 0.1f * DataPersister.script.SFXVolume;
        gameObject.GetComponent<AudioSource>().Play();
    }
}
