using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Food : MonoBehaviour
{
    public Collider2D foodArea;//foodArea不空格
    /*駱駝命名法 變數名: myNamelsMan
                        小大    大  */
    // Start is called before the first frame update
    void Start()
    {
        RandomPosition();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        // ctrl/ 全上註解
        // Debug.Log(collision);
        // //bounds 碰撞器的邊界
        // Debug.Log(foodArea.bounds.min.x);
        // Debug.Log(foodArea.bounds.max.x);
        // Debug.Log(foodArea.bounds.min.y);
        // Debug.Log(foodArea.bounds.max.y);

        /*Random.Range(foodArea.bounds.min.x, foodArea.bounds.max.x);
        Random.Range(foodArea.bounds.min.y, foodArea.bounds.max.y);*/  //可刪
                        //Vector3改變數值要加new
        /*transform.position = new Vector3(
            Random.Range(foodArea.bounds.min.x, foodArea.bounds.max.x),
            Random.Range(foodArea.bounds.min.y, foodArea.bounds.max.y),
            0);*/ //刪
        //;前可隨意換行
        RandomPosition();
    }
    //打包
    void RandomPosition()
    {
          transform.position = new Vector3(
            Random.Range(foodArea.bounds.min.x, foodArea.bounds.max.x),
            Random.Range(foodArea.bounds.min.y, foodArea.bounds.max.y),
            0);   
    }
}
