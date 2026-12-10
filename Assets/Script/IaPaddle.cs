using System.Runtime.CompilerServices;
using Unity.VisualScripting;
using UnityEngine;

public class IaPaddle : MonoBehaviour

{

    [SerializeField] private float speed;
    private SwapBallScript ball;

    void Start()
    {

        ball = FindAnyObjectByType(typeof(SwapBallScript)) as SwapBallScript;
    }

    // Update is called once per frame
    void FixedUpdate()
    {

       if (ball != null && ball.isMoving == true)
        {
            if (ball.transform.position.y > transform.position.y)
            {
                transform.Translate(Vector2.up * speed * Time.deltaTime);
            }
            else if (ball.transform.position.y < transform.position.y)
            {
                transform.Translate(Vector2.down * speed * Time.deltaTime);
            }

           
        }

        // Exemplo: fazer a IA tentar rebater usando a parte superior do paddle
        

    }
   
    
}
