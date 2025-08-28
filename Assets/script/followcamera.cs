using UnityEngine;

public class NewMonoBehaviourScript : MonoBehaviour
{
    public Transform player;
    public Vector3 offset;
    void Update()
    { // small t transform is the position of the object on which this script is sitting on
        transform.position = player.position +offset;
    }
}
