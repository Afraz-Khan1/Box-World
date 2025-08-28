using UnityEngine;

public class obstacle : MonoBehaviour
{
    public Transform player;

    // Update is called once per frame
    private void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player").transform; // you need this as making prefabe and using any gameobject you need tag thing. because your prefabe is in assets and gameobjets in hirarchy so we need tag to access them.
    }
    void Update()
    {
       if(transform.position.z < player.position.z - 10)
        {
            Destroy(gameObject);
        } 
    }

}
