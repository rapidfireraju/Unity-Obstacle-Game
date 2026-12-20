
using UnityEngine;
using UnityEngine.UIElements;

public class followPlayer : MonoBehaviour
{

    public Vector3 offset;
    public Transform player; 
    // Update is called once per frame
    void Update()
    {

        transform.position = player.position + offset;
    }
}
