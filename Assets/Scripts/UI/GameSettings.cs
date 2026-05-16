using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public static class GameSettings
{

    public static bool CameraShakeEnabled =>
        PlayerPrefs.GetInt("CameraShake", 1) == 1;

    public static bool DamageFlashEnabled =>
        PlayerPrefs.GetInt("DamageFlash", 1) == 1;
  
}
