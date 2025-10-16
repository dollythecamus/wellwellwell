using UnityEngine;

public class PointDrop : MonoBehaviour
{
    public int points = 10;
    static private int total_points = 0;

    public void applyPoints() {
        total_points += points;
        Debug.Log($"Won {points} points! || Total Points: {total_points}");
    }
}
