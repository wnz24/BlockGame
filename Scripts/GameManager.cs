//using UnityEngine;

//public class GameManager : MonoBehaviour
//{
    
//    void Update()
//    {
//        if (ScoreManager.instance.lives <= 0)
//        {
//            StopGame();
//        }
//    }

//    void StopGame()
//    {
//        // Freeze time
//        Time.timeScale = 0f;

//        // Or disable all scripts you want
//        MonoBehaviour[] scripts = Object.FindObjectsByType<MonoBehaviour>(FindObjectsSortMode.None);
//        foreach (MonoBehaviour script in scripts)
//        {
//            if (script != null)
//            {
//                script.enabled = false;
//            }

//        }
//    }
//}
