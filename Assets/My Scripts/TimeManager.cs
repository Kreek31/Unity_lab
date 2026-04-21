using UnityEngine;

public class TimeManager : MonoBehaviour
{
    public float time_modifier = 0.5f;
    
    public void OnActivate()
    {
        Time.timeScale = time_modifier;
        foreach (var src in FindObjectsByType<AudioSource>(FindObjectsSortMode.None))
        {
            src.pitch = Time.timeScale;
        }
        //AudioListener.pause = true;
    }

    public void OnDeactivate()
    {
        Time.timeScale = 1f;
        foreach (var src in FindObjectsByType<AudioSource>(FindObjectsSortMode.None))
        {
            src.pitch = Time.timeScale;
        }
        //AudioListener.pause = false;
        //Time.fixedDeltaTime = 1f;
    }
}
