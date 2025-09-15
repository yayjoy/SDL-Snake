using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Snake : MonoBehaviour

{
    public GameUI gameUI;

    public GameAudio gameAudio;
    Vector3 direction;
    public float speed;
    
    public Transform bodyPrefab;

    public List<Transform> bodies = new List<Transform>();

    // Start is called before the first frame update
    void Start()
    {
        //Debug.Log(transform.position);
        Time.timeScale = speed;//0.1f

        ResetStage();
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.W) && direction != Vector3.down)
        {
            //Debug.Log("w");
            //transform.Translate(0,1,0);
            direction = Vector3.up;
        }
        if (Input.GetKeyDown(KeyCode.S) && direction != Vector3.up)
        {
            //Debug.Log("s");
            
            direction = Vector3.down;
        }
        if (Input.GetKeyDown(KeyCode.A) && direction != Vector3.right)
        {
            //Debug.Log("a");
            
            direction = Vector3.left;
        }
        if (Input.GetKeyDown(KeyCode.D) && direction != Vector3.left)
        {
            //Debug.Log("d");
            
            direction = Vector3.right;
        }
        //transform.Translate(direction);
         //transform.Translate(direction * Time.deltaTime);
                                         //滑順的移動//小數增加
    }
    private void FixedUpdate()
    //一秒50次
     {   //反過來寫        //Count 數據總長度 
        for (int i = bodies.Count-1; i > 0; i--)
        {
            bodies[i].position = bodies[i-1].position; 
        }
        transform.Translate(direction);//頭部移動
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Food"))
        {
            // Instantiate(bodyPrefab);
            bodies.Add(Instantiate(bodyPrefab
            , transform.position
            , Quaternion.identity));
            //Rotation 0,0,0

            gameUI.AddScore();
            gameAudio.PlayEatSound();
        }

        if (collision.CompareTag("obstacle"))
        {
            Debug.Log("gmae over");

            ResetStage();
            gameAudio.ReplayBackgroundMusic();
        }
    }
    void ResetStage()
    {
        transform.position = Vector3.zero;
        direction = Vector3.zero;

        for (int i = 1; i < bodies.Count; i++)
        {
            Destroy(bodies[i].gameObject);
        }
        bodies.Clear(); //清除List的數據
        bodies.Add(transform); //把頭加進List

        gameUI.ResetScore();
    }
}