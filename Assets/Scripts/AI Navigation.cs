using UnityEngine;
using UnityEngine.AI;

public class AINavigation : MonoBehaviour
{
    float moveSpeed = 3f;
    Vector2 movementRange = new Vector2(17f, 9.5f);
    public Vector3 targetDestination = Vector3.zero;
    float searchTimer = 0;
    float searchTimeMin = 1f;
    float searchTimeMax = 4f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        targetDestination += transform.position;
    }

    // Update is called once per frame
    void Update()
    {
        if (Vector3.Distance(transform.position, targetDestination) > 0.05f)
        {
            transform.position += (targetDestination - transform.position).normalized * moveSpeed * Time.deltaTime;
        }
        else
        {
            if (searchTimer > 0)
            {
                searchTimer -= Time.deltaTime;
            }
            else
            {
                PickNewDestination();
            }
        }
    }

    void PickNewDestination()
    {
        Vector3 desiredDestination = new Vector3(Random.Range(-movementRange.x / 2, movementRange.x / 2), 0, Random.Range(-movementRange.y / 2, movementRange.y / 2));
        if (NavMesh.SamplePosition(desiredDestination, out var hit, 9, 3))
        {
            searchTimer = Random.Range(searchTimeMin, searchTimeMax);
            targetDestination = hit.position;
        }
    }
}
