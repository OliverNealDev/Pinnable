using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public class CollectableScript : MonoBehaviour
{
    private string CollectableType;
    private int CollectableTypePicker;

    private float ScaleTimer;
    private float ScaleX;
    private float ScaleY;

    // Start is called before the first frame update
    void Start()
    {
        ScaleTimer = 0;

        CollectableTypePicker = UnityEngine.Random.Range(1, 4);
        if (CollectableTypePicker == 1)
        {
            CollectableType = "GroundValue";
            gameObject.tag = "GroundValue";
        }
        else if (CollectableTypePicker == 2)
        {
            CollectableType = "ZeroGravity";
            gameObject.tag = "ZeroGravity";
        }
        else
        {
            CollectableType = "PacMan";
            gameObject.tag = "PacMan";
        }
    }

    // Update is called once per frame
    void Update()
    {
        ScaleTimer += Time.deltaTime;

        if (CollectableSpawnerScript.collectablespawnerscript.isGroundValueActive
            || CollectableSpawnerScript.collectablespawnerscript.isZeroGravityActive
            || CollectableSpawnerScript.collectablespawnerscript.isPacManActive)
        {
            Destroy(gameObject); // Kills itself if a powerup is already active / just became active
        }

        transform.Translate(2 * Time.deltaTime, 0, 0); // Moves top row of pins to the right

        if (transform.position.x >= 11)
        {
            Destroy(gameObject); // Out of bounds
        }
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.name == "Marble(Clone)")
        {
            if (CollectableType == "GroundValue")
            {
                CollectableSpawnerScript.collectablespawnerscript.isGroundValueActive = true;
                CollectableSpawnerScript.collectablespawnerscript.GroundValueTimer = 10;
            }
            else if (CollectableType == "ZeroGravity")
            {
                CollectableSpawnerScript.collectablespawnerscript.isZeroGravityActive = true;
                CollectableSpawnerScript.collectablespawnerscript.ZeroGravityTimer = 10;
            }
            else
            {
                CollectableSpawnerScript.collectablespawnerscript.isPacManActive = true;
                CollectableSpawnerScript.collectablespawnerscript.PacManTimer = 10;
            }

            if (ScaleTimer < 0.1f)
            {
                ScaleX = transform.localScale.x;
                ScaleY = transform.localScale.y;

                ScaleX += 1 * Time.deltaTime;
                ScaleY += 1 * Time.deltaTime;
                transform.localScale = new Vector3(ScaleX, ScaleY);

            }
            else if (ScaleTimer >= 0.1f)
            {
                Destroy(gameObject);
            }
        }

    }
}
