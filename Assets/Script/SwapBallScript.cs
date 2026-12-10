using NUnit.Framework.Internal.Filters;
using System.Collections;
using Unity.VisualScripting;
using UnityEditor.Experimental.GraphView;
using UnityEngine;
using UnityEngine.InputSystem.Controls;
using UnityEngine.UIElements;



public class SwapBallScript : MonoBehaviour
{
    private Rigidbody2D rb;
    private SpriteRenderer sr;
    
    [SerializeField] public float ballSpeed;
    [SerializeField] private float rotationBallSpeed = 360f;
    [SerializeField] private float timeToMoveBall;
    [SerializeField] private float contagemRegressiva = 0.5f;
    public bool isMoving;
    
    

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        sr = GetComponent<SpriteRenderer>();
        Invoke(methodName:"Launch", timeToMoveBall);
        isMoving = false;
    }


    private void Launch()

    {
        Vector2 direction = Vector2.zero;

        if(Random.value <= 0.5f)
        {
            direction = Vector2.left;

        }
        else
        {
            direction = Vector2.right;
        }

        direction.y = Random.Range(-0.5f, 0.5f);
        rb.linearVelocity = direction * ballSpeed;
        isMoving = true;
    }

    private void Update()
    {
        transform.Rotate(0f, 0f, rotationBallSpeed * Time.deltaTime);
        Debug.Log(ballSpeed);
        int randomDash = Random.Range(0, 15);


      
    }
    private void OnCollisionEnter2D(Collision2D other)
    {
        if (other.gameObject.tag == "downWall")
        {
            ballSpeed += 2.5f;
        }
        if (other.gameObject.tag == "upWall")
        {
            ballSpeed += 2.5f;
        }
        if (other.gameObject.tag == "playerPaddle")
        {
            ballSpeed += 2.5f;
        }
        if (other.gameObject.tag == "CPU")
        {
            ballSpeed += 2.5f;
           
        }
        if (ballSpeed > 350)
        {
            ballSpeed = 350;
        }
    }


    public void ResetBall()
    {
        rb.linearVelocity = Vector2.zero;
        transform.position = Vector2.zero;

        //Invoke("Launch", timeToMoveBall);
        isMoving = false;
        StartCoroutine(PlayBallRoutine());
        ballSpeed = 10.0f;
    }
    
    private IEnumerator PlayBallRoutine()
    {
        sr.enabled = true;
        yield return new WaitForSeconds(0.5f);
        sr.enabled = false;
        yield return new WaitForSeconds(0.5f);
        sr.enabled = true;
        yield return new WaitForSeconds(0.5f);
        sr.enabled = false;
        yield return new WaitForSeconds(0.5f);
        sr.enabled = true;
        

        Launch();

    }

} 