using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System;
using System.Diagnostics;
using UnityEditor;

public class CannonScript : MonoBehaviour
{

    public bool IsCannonMoving;
    public float CannonXccel;
    public float CannonSpeed;

    public float CannonX;

    public static CannonScript cannonscript;

    public int Ammo;
    public float CannonCooldown;
    public float InitialFireRate;
    public float FireRate;
    public float CollectableFireRate;
    private int PointsForFireRate;
    private int PointsForFireRateRedeemed;

    public float CannonMaxPatience;
    public float CannonPatience;
    public float CannonProximity;

    public string CannonDirection;

    //private 


    // Start is called before the first frame update
    void Start()
    {
        CannonDirection = "none";
        CannonSpeed = 1;

        FireRate = 3000;
        InitialFireRate = FireRate;
        PointsForFireRate = 0;
        PointsForFireRateRedeemed = 0;

        CannonMaxPatience = 5;
        CannonPatience = CannonMaxPatience;

        cannonscript = this;

        Ammo = 5;

        transform.position = new Vector2(0, 5.6f); // Resets cannon position
        CannonXccel = 0.2f;
        IsCannonMoving = false;
         
    }

    // Update is called once per frame
    void Update()
    {
        CannonCooldown += Time.deltaTime;
        


        if (FireRate > 1000)
        {
            FireRate = (int)Math.Ceiling(InitialFireRate - (PlayerController.playercontroller.TimeAlive * 100));
        }
        else
        {
            FireRate = 1000;
        }

        if (CollectableSpawnerScript.collectablespawnerscript.isGroundValueActive)
        {
            FireRate = 500;
        }

        if (PlayerController.playercontroller.TimeAlive < 1)
        {
            FireRate = 550;
        }

        CannonX = transform.position.x;

        CannonProximity = CannonX - PlayerController.playercontroller.PlayerPosition.x;
        if (CannonProximity < 0)
        {
            CannonProximity = CannonProximity - (CannonProximity * 2);
        }

        CannonPatience -= Time.deltaTime;

        if (CannonX < PlayerController.playercontroller.PlayerPosition.x && CannonProximity > 0.1f)
        {
            Main.main.Input2 = "right";
        }
        if (CannonX > PlayerController.playercontroller.PlayerPosition.x && CannonProximity > 0.1f)
        {
            Main.main.Input2 = "left";
        }

        if (CannonProximity < 0.1f)
        {
            CannonXccel = 0.2f;
        }
    }
}
