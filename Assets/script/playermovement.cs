using UnityEngine;

public class playermovement : MonoBehaviour
{
    public Rigidbody rb;
    public float sidespeed;
    public float forwardspeed;
    public logicscript_button_also logic;
    public spawner spawn;
    void Update()
    {

        rb.AddForce(0, 0, forwardspeed);
        

        float move = Input.GetAxis("Horizontal");
        rb.AddForce(move * sidespeed * Time.deltaTime,0, 0, ForceMode.VelocityChange);
        if(rb.position.y < -10)
        {
            logic.Gameover();
            spawn.enabled = false;
        }
    }

    
}
