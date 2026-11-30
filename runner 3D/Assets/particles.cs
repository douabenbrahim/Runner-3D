using UnityEngine;

public class particles : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public GameObject objectToActivate;

    void Start()
    {
        objectToActivate.SetActive(false);
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.G))
        {
            objectToActivate.SetActive(true);
        }
    }
}