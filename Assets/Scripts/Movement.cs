using UnityEngine;

public class Movement : MonoBehaviour
{
    [SerializeField]
    private float speed = 6f;
    // Update is called once per frame
    void Update()
    {
        float movementX = Input.GetAxis("Horizontal");
        float movementY = Input.GetAxis("Vertical");

        transform.Translate(new Vector3(movementX, movementY, 0) * Time.deltaTime*speed);
    }
}
