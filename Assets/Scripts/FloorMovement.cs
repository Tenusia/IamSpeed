using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FloorMovement : MonoBehaviour
{
    [SerializeField] float floorSpeed = 5f;

    void Update()
    {
        transform.Translate(Vector3.back * floorSpeed * Time.deltaTime);
    }

    public float GetCurrentFloorSpeed()
    {
        return floorSpeed;
    }

    public void UpdateSpeed(float speed)
    {
        floorSpeed += speed;
    }
}
