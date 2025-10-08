using UnityEngine;

[RequireComponent(typeof(Renderer))]
public class MovementGoal : MonoBehaviour
{
    public Collider PlayerCollider;
    public Material UnsatisfiedMaterial;
    public Material SatisfiedMaterial;

    void OnTriggerEnter(Collider other)
    {
        if (other == PlayerCollider)
        {
            print("Oh hey player!");
            GetComponent<Renderer>().material = SatisfiedMaterial;
        }
    }

}
