//using UnityEngine;

//public class Room : MonoBehaviour
//{
//    [SerializeField] private GameObject[] enemies;
//    private Vector3[] initialPosition;

//    private void Awake()
//    {
//        //Save the initial positions of the enemies
//        initialPosition = new Vector3[enemies.Length];
//        for (int i = 0; i < enemies.Length; i++)
//        {
//            if (enemies[i] != null)
//                initialPosition[i] = enemies[i].transform.position;
//        }
//    }
//    public void ActivateRoom(bool _status)
//    {
//        //Activate/deactivate enemies
//        for (int i = 0; i < enemies.Length; i++)
//        {
//            if (enemies[i] != null)
//            {
//                enemies[i].SetActive(_status);
//                enemies[i].transform.position = initialPosition[i];
//            }
//        }
//    }
//}

using UnityEngine;

public class Room : MonoBehaviour
{
    [SerializeField] private GameObject[] enemiesAndTraps;
    [SerializeField] private bool startActive = false;

    private Vector3[] initialPosition;

    private void Awake()
    {
        // Save the initial positions of all enemies and moving traps in this room
        initialPosition = new Vector3[enemiesAndTraps.Length];
        for (int i = 0; i < enemiesAndTraps.Length; i++)
        {
            if (enemiesAndTraps[i] != null)
                initialPosition[i] = enemiesAndTraps[i].transform.position;
        }

        // Ensure rooms you haven't entered yet start deactivated
        ActivateRoom(startActive);
    }

    public void ActivateRoom(bool _status)
    {
        for (int i = 0; i < enemiesAndTraps.Length; i++)
        {
            if (enemiesAndTraps[i] != null)
            {
                enemiesAndTraps[i].SetActive(_status);
                enemiesAndTraps[i].transform.position = initialPosition[i];
            }
        }
    }
}