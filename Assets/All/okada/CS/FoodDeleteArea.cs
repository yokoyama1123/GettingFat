using UnityEngine;

public class FoodDeleteArea : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        // H‚×•¨íœ
        if (other.CompareTag("Meat") || other.CompareTag("Vegetable"))
        {
            Destroy(other.gameObject);
        }
    }
}
