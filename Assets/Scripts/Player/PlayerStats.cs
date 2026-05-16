using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerStats : MonoBehaviour
{

    public int shotsFired { get; private set; }
    public int shotsHit { get; set; }

    public void RecordShot()
    {
        shotsFired++;
    }


    public void RecordHit()
    {
        shotsHit++;
    }


    public float GetAccuracy()
    {
        if (shotsFired == 0) 
            return 0f;
        return (float)shotsHit / shotsFired * 100f;

    }
  
}
