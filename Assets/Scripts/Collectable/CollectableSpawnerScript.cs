using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CollectableSpawnerScript : MonoBehaviour
{
    [SerializeField] private GameObject CollectablePrefab;

    public static CollectableSpawnerScript collectablespawnerscript;

    public float SpawnChance;

    public bool isGroundValueActive;
    public float GroundValueTimer;

    public bool isZeroGravityActive;
    public float ZeroGravityTimer;

    public bool isPacManActive;
    public float PacManTimer;

    public float TimeSinceLastCollectableSpawned;
    public float TimeSinceSpawnChance;
    public int PointsSinceLastCollectableSpawned;
    public int PointsRedeemed;

    public bool PlayerIntroducedToCollectable;

    // Start is called before the first frame update
    void Start()
    {
        collectablespawnerscript = this;

        SpawnChance = 0;

        isGroundValueActive = false;
        GroundValueTimer = 0;

        isZeroGravityActive = false;
        ZeroGravityTimer = 0;

        isPacManActive = false;
        PacManTimer = 0;

        TimeSinceLastCollectableSpawned = 0;
        TimeSinceSpawnChance = 0;
        PointsSinceLastCollectableSpawned = 0;
        PointsRedeemed = 0;

        PlayerIntroducedToCollectable = false;
    }

    // Update is called once per frame
    void Update()
    {
        if (PointsRedeemed < Main.main.Points)
        {
            PointsSinceLastCollectableSpawned = Main.main.Points - PointsRedeemed;
        }

        if (PlayerController.playercontroller.TimeAlive > 60 && PlayerIntroducedToCollectable == false) // Guarentees a collectable at 60 seconds to introduce to the player, and will consistently spawn collectables until the player dies
        {
            SpawnCollectable();
            PlayerIntroducedToCollectable = true;
        }

        if (PlayerIntroducedToCollectable == true
            && !CollectableSpawnerScript.collectablespawnerscript.isGroundValueActive
            && !CollectableSpawnerScript.collectablespawnerscript.isZeroGravityActive
            && !CollectableSpawnerScript.collectablespawnerscript.isPacManActive)
        {
            TimeSinceLastCollectableSpawned += Time.deltaTime;
            if (TimeSinceLastCollectableSpawned > 5)
            {
                TimeSinceSpawnChance += Time.deltaTime;
                if (TimeSinceSpawnChance > 1)
                {
                    if (TimeSinceLastCollectableSpawned > 10)
                    {
                        SpawnCollectable();
                    }
                    else
                    {
                        SpawnChance = (int)Math.Ceiling(TimeSinceLastCollectableSpawned + PointsSinceLastCollectableSpawned);
                        if (UnityEngine.Random.Range(0, (2000 + SpawnChance)) > 2000)
                        {
                            SpawnCollectable();
                        }
                        TimeSinceSpawnChance = 0;
                    }

                }

            }
            
        }


        if (isGroundValueActive)
        {
            GroundValueTimer -= Time.deltaTime;

            if (GroundValueTimer <= 0)
            {
                isGroundValueActive = false;
            }
        }
        if (isZeroGravityActive)
        {
            ZeroGravityTimer -= Time.deltaTime;

            if (ZeroGravityTimer <= 0)
            {
                Physics2D.gravity = new Vector3(0, Main.main.Gravity, 0f);
                isZeroGravityActive = false;
            }
            else
            {
                Physics2D.gravity = new Vector3(0, Main.main.Gravity / 10, 0f);
            }
        }
        if (isPacManActive)
        {
            PacManTimer -= Time.deltaTime;

            if (PacManTimer <= 0)
            {
                isPacManActive = false;
            }
        }


    }

    void SpawnCollectable()
    {
        SpawnChance = 0;
        TimeSinceLastCollectableSpawned = 0;
        PointsRedeemed += PointsSinceLastCollectableSpawned;
        PointsSinceLastCollectableSpawned = 0;

        Instantiate(CollectablePrefab, new Vector2(-11, -1f), Quaternion.identity);
    }
}
