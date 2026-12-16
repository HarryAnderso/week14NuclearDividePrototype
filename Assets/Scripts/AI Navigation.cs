using UnityEngine;
using UnityEngine.AI;
using UnityEngine.InputSystem;

public class AINavigation : MonoBehaviour
{
    float moveSpeed = 3f;
    Vector2 movementRange = new Vector2(17f, 9.5f);
    public Vector3 targetDestination = Vector3.zero;
    float searchTimer = 0;
    float searchTimeMin = 1f;
    float searchTimeMax = 4f;
    float promptRange = 2f;
    public bool prompted = false;
    public RectTransform AIPromptRef;
    Vector3 mousePos = Vector3.zero;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        targetDestination += transform.position;
    }

    // Update is called once per frame
    void Update()
    {
        if (!prompted)
        {
            mousePos = new Vector3((Mouse.current.position.ReadValue().x - Screen.width / 2) / Screen.width * 17f, 0, (Mouse.current.position.ReadValue().y) / Screen.height * 9.5f);
            if (Mouse.current.leftButton.wasPressedThisFrame)
            {
                
                if (Vector3.Distance(mousePos, transform.position) < promptRange)
                {
                    prompted = true;
                    AIPromptRef.anchoredPosition = new Vector2(Mathf.Clamp(Mouse.current.position.ReadValue().x, 100, 600), Mathf.Clamp(Mouse.current.position.ReadValue().y, 50, 350));
                    AIPromptRef.gameObject.SetActive(true);
                }
            }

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

    public void Unprompt()
    {
        prompted = false;
    }
}
