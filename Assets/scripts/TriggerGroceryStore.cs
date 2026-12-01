using UnityEngine;
using UnityEngine.SceneManagement;

public class TriggerGroceryStore : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void GoToGroceryStore()
    {
        if (GlobalVariables.currentPhase == Phases.Closing)
        {
            IngredientStock.ClearAll();
            GlobalVariables.currentPhase = Phases.Groceries;
            if(OrderBook.acceptedOrders.Count != 0)
            {
                SceneManager.LoadScene("PreGroceryStore");
            }
            else
            {
                SceneManager.LoadScene("groceryStoreScene");
            }
        }
    }
}
