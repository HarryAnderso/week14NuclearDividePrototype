using UnityEngine;
using UnityEngine.InputSystem;

public class EyeTracker : MonoBehaviour
{
    public Transform objectToLookAt;
    public bool lookingAtPlayer = true;
    float searchTimer = 0;
    float searchTimeMin = 1f;
    float searchTimeMax = 4f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (lookingAtPlayer)
        {
            transform.LookAt(objectToLookAt);
        }
        else
        {
            transform.LookAt(Mouse.current.position.ReadValue());
        }

        if (searchTimer > 0)
        {
            searchTimer -= Time.deltaTime;
        }
        else
        {
            lookingAtPlayer = !lookingAtPlayer;
            searchTimer = Random.Range(searchTimeMin, searchTimeMax);
        }
    }
}
