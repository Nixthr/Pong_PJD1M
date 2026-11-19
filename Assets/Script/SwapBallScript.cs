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
    
    [SerializeField] private float ballSpeed;
    [SerializeField] private float rotationBallSpeed = 360f;
    [SerializeField] private float timeToMoveBall;
    [SerializeField] private float contagemRegressiva = 0.5f;
    
    

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        sr = GetComponent<SpriteRenderer>();
        Invoke(methodName:"Launch", timeToMoveBall);
        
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
    }

    private void Update()
    {
        transform.Rotate(0f, 0f, rotationBallSpeed * Time.deltaTime);
    }
    public void ResetBall()
    {
        rb.linearVelocity = Vector2.zero;
        transform.position = Vector2.zero;

      
        StartCoroutine(PlayBallRoutine());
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