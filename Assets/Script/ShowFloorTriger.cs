using UnityEngine;

public class ShowFloorTriger : MonoBehaviour
{
    [SerializeField] private VanishFloorGroup targetGroop;

    private void OnTriggerEnter(Collider other)
    {
        if(other.CompareTag("Player"))
        {
            Debug.Log("Œ©‚¦‚é");
            targetGroop.ShowAll();
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            targetGroop.HideAll();
        }
    }
}
