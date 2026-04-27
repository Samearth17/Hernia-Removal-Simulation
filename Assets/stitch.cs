using UnityEngine;

public class stitch : MonoBehaviour
{

    void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("layer1"))
        {
            Debug.Log("Layer1 detected! Enabling one object from Layer2.");
            ActivateNextLayer("layer2");
        }
        else if (other.gameObject.CompareTag("layer2"))
        {
            Debug.Log("Layer2 detected! Enabling one object from Layer3.");
            ActivateNextLayer("layer3"); 
        }
        else if (other.gameObject.CompareTag("layer3"))
        {
            Debug.Log("Layer3 detected! Finalizing stitch.");
            // Logic for final layer
        }
    }

    void SetObjectsActiveByTag(string tag, bool isActive)
    {
        GameObject[] objects = GameObject.FindGameObjectsWithTag(tag);
        foreach (GameObject obj in objects)
        {
            obj.SetActive(isActive);
        }
    }

    void ActivateNextLayer(string tag)
    {
        GameObject[] objects = GameObject.FindGameObjectsWithTag(tag);
        foreach (GameObject obj in objects)
        {
            if (!obj.activeSelf) // Activate only the first inactive object
            {
                obj.SetActive(true);
                break; // Stop after activating one object
            }
        }
    }
}
