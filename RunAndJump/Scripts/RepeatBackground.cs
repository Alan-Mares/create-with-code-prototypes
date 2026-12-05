using UnityEngine;

public class RepeatBackground : MonoBehaviour
{
    private Vector3 startPos;
    private float repeatWidth;

    void Start()
    {
        startPos = transform.position;

        BoxCollider backgroundCollider = GetComponent<BoxCollider>();
        if (backgroundCollider != null)
        {
            repeatWidth = backgroundCollider.size.x / 2f;
        }
        else
        {
            repeatWidth = 25f;
        }
    }

    void Update()
    {
        if (transform.position.x < startPos.x - repeatWidth)
        {
            transform.position = startPos;
        }
    }
}
