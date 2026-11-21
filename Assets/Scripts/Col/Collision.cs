using UnityEngine;

public class Collision : MonoBehaviour { }

public struct SPHERE
{
    public int ID;
    public Vector3 position;
    public Vector3 prevPos;
    public Vector3 velocity;
    public Vector3 accele;
    public float radius;
    public float weight;
    public float scale;
}