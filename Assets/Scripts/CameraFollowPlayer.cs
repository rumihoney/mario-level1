using UnityEngine;

public class CameraFollowPlayer : MonoBehaviour
{
    public Transform target;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
        {
            target = player.transform;
        }
    }

    // Update is called once per frame
    void LateUpdate()
    {
        if (!target)
        {
            return;
        }
        if (target.position.x > transform.position.x)
        {
            Vector3 wantedPos = transform.position;
            wantedPos.x = target.position.x;
            transform.position = wantedPos;
        }
    }
}
