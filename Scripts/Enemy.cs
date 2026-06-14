using UnityEngine;

public class Enemy : MonoBehaviour
{

    public float speed = 2f;
    public float distance = 5f;

    Vector3 startPos;
    SpriteRenderer sR;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        startPos = transform.position;
        sR = GetComponent<SpriteRenderer>();
    }

    // Update is called once per frame
    void Update()
    {
        float newX= startPos.x + Mathf.PingPong(Time.time * speed, distance);
        transform.position = new Vector3(newX, transform.position.y, transform.position.z);

        sR.flipX = (Time.time * speed) % (distance * 2) < distance;
    }

}
