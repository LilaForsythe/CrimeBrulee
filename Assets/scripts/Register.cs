using UnityEngine;

public class Register : MonoBehaviour
{
    //public GlobalVariables globalVariables;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void OnMouseDown()
    {
        switch (GlobalVariables.currentPhase)
        {
            case Phases.Break:
                GlobalVariables.currentPhase = Phases.TakingOrders;
                break;

            case Phases.TakingOrders:
                GlobalVariables.currentPhase = Phases.Closing;
                break;

            case Phases.Baking:
                //only open the shop once every order is baked
                int total = OrderBook.acceptedOrders.Count;
                int ready = OrderBook.OrdersWithStatus(OrderStatus.Ready).Count;
                if (total > 0 && ready == total)
                {
                    GlobalVariables.currentPhase = Phases.Serving;
                }
                break;

            case Phases.Serving:
                //only go on break once every customer has been served
                if (OrderBook.OrdersWithStatus(OrderStatus.Ready).Count == 0)
                {
                    GlobalVariables.currentPhase = Phases.Break;
                }
                break;
        }

        Debug.Log("Current Phase: " + GlobalVariables.currentPhase.ToString());
    }
}
