using System.Runtime.CompilerServices;
using Unity.VisualScripting;
using UnityEngine;

public class IaPaddle : MonoBehaviour

{

    [SerializeField] private float speed;
    private SwapBallScript ball;
    private int paddleHeight;
    private int ballY;
    private Collider2D cl2D;
    private float MoveY;
    private Rigidbody2D rb2d;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

        ball = FindAnyObjectByType(typeof(SwapBallScript)) as SwapBallScript;
    }

    // Update is called once per frame
    void FixedUpdate()
    {

       if (ball != null && ball.isMoving == true)
        {
            if (ball.transform.position.y > rb2d.transform.position.y)
            {
                MoveY = rb2d.position.y + 1 * speed * Time.fixedDeltaTime;
            }
            else if (ball.transform.position.y < rb2d.transform.position.y)
            {
                MoveY = rb2d.position.y - 1 * speed * Time.fixedDeltaTime;
            }

            MoveY = Mathf.Clamp(MoveY, -3f, 3f);

            Vector2 movimento = new Vector2(rb2d.position.x, MoveY);

            rb2d.MovePosition(movimento);
        }

        // Exemplo: fazer a IA tentar rebater usando a parte superior do paddle
        float edgeOffset = paddleHeight * 5.5f;
        float desiredCenterY = ballY + edgeOffset;

    }
   
    
}
