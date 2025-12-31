using System.Collections;
using System.Collections.Generic;
using System.Drawing;
using UnityEngine;
using UnityEngine.Android;

public class PointCounter : MonoBehaviour
{
    int points = 0;
    
    void Update()
    {
        
    }

    void OnTriggerEnter(Collider other)
    {
        points += 1;
    }

    public int GetCurrentScore()
    {
        return points;
    }
}
