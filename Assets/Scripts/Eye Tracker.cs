using UnityEngine;
using UnityEngine.InputSystem;

public class EyeTracker : MonoBehaviour
{
    public Transform objectToLookAt;
    public Transform rightEye;
    public Transform leftEye;

    bool lookingAtPlayer = false;
    float searchTimer = 0;
    float searchTimeMin = 4f;
    float searchTimeMax = 7f;
    float lerpTime = -1;
    public AnimationCurve curve;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        Vector3 mousePos = new Vector3((Mouse.current.position.ReadValue().x - Screen.width / 2) / Screen.width * 17f, 4, (Mouse.current.position.ReadValue().y) / Screen.height * 9.5f);
        if (lookingAtPlayer)
        {
            leftEye.LookAt(Vector3.Lerp(mousePos, objectToLookAt.position, lerpTime - searchTimer));
            rightEye.LookAt(Vector3.Lerp(mousePos, objectToLookAt.position, lerpTime - searchTimer));
        }
        else
        {
            leftEye.LookAt(Vector3.Lerp(objectToLookAt.position, mousePos, lerpTime - searchTimer));
            rightEye.LookAt(Vector3.Lerp(objectToLookAt.position, mousePos, lerpTime - searchTimer));
        }

        if (searchTimer > 0)
        {
            searchTimer -= Time.deltaTime;
        }
        else
        {
            lookingAtPlayer = !lookingAtPlayer;
            searchTimer = Random.Range(searchTimeMin, searchTimeMax);
            lerpTime = searchTimer - 1;
        }
    }
}
