using UnityEngine;

public class spawner : MonoBehaviour
{
    public GameObject obstacle;
    public Transform player;
    public float spawnrate;
    public float timercube=0;
    private float x = 4.33f;
    

    // Update is called once per frame
    void Update()
    {
        transform.position= new Vector3(transform.position.x,transform.position.y,player.position.z+80) ;
        if (timercube < spawnrate)
        {
            timercube += Time.deltaTime;
        }
        else
        {
            spawnercube();
            timercube = 0;
        }
    }

    public void spawnercube()
    {
        float horizontal1 = -x;
        float horizontal2 = 0f;
        Instantiate(obstacle, new Vector3(Random.Range(horizontal1,horizontal2), transform.position.y,transform.position.z),transform.rotation);
        horizontal1 = 0.5f;
        horizontal2 = x;
        Instantiate(obstacle, new Vector3(Random.Range(horizontal1,horizontal2), transform.position.y, transform.position.z), transform.rotation);
    }

    
}
