using UnityEngine;

public class FollowCursor : MonoBehaviour
{
    [SerializeField] private Vector3 offset;

    void Update()
    {
        transform.position = Camera.main.ScreenToWorldPoint(Input.mousePosition + offset);
    }
}
