using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Scrap : MonoBehaviour
{
    [SerializeField] private Sprite Scrap1;
    [SerializeField] private Sprite Scrap2;
    [SerializeField] private Sprite Scrap3;

    [SerializeField] private Sprite Scrap1Rust;
    [SerializeField] private Sprite Scrap2Rust;
    [SerializeField] private Sprite Scrap3Rust;

    private float XInfluence;
    private float YInfluence;

    // Start is called before the first frame update
    void Start()
    {
        if (Random.Range(1, 3) == 1) // 1/3 chance to NOT be rusty
        {
            if (Random.Range(1, 3) == 1) // 50% chance
            {
                GetComponent<SpriteRenderer>().sprite = Scrap1;
            }
            else if (Random.Range(1, 3) == 1) // 25% chance
            {
                GetComponent<SpriteRenderer>().sprite = Scrap2;
            }
            else // 12.5% chance
            {
                GetComponent<SpriteRenderer>().sprite = Scrap3;
            }
        }
        else
        {
            if (Random.Range(1, 3) == 1) // 50% chance
            {
                GetComponent<SpriteRenderer>().sprite = Scrap1Rust;
            }
            else if (Random.Range(1, 3) == 1) // 25% chance
            {
                GetComponent<SpriteRenderer>().sprite = Scrap2Rust;
            }
            else // 12.5% chance
            {
                GetComponent<SpriteRenderer>().sprite = Scrap3Rust;
            }
        }

        transform.position = new Vector2(Random.Range(-10, 10), 7);

        XInfluence = Random.Range(-10, 10);
        XInfluence /= 10f;

        YInfluence = Random.Range(-10, -5);
    }

    // Update is called once per frame
    void Update()
    {
        transform.Translate(XInfluence * Time.deltaTime, YInfluence * Time.deltaTime, 0);

        if (transform.position.y < -10)
        {
            Destroy(gameObject);
        }
    }
}
