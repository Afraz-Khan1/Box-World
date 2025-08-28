using UnityEngine;

public class collisions : MonoBehaviour
{
    public playermovement movement; // script
    public spawner spawn; // another script
    public logicscript_button_also logic;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void OnCollisionEnter(Collision collisionInfo)
    {
        if (collisionInfo.collider.tag == "obstical")
        {
            movement.enabled = false;
            spawn.enabled = false;
            logic.Gameover(); // gameover screen activated here.
        }
    }
}
