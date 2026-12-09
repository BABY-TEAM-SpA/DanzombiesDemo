using UnityEngine;

public class DanceBarModel : Service<DanceBarModel>
{
    
    private FlowState currentState = FlowState.Normal;
    private float currentFlow;
    private bool isFilled;
    
   
    public bool IsFilled => isFilled;
    
    [SerializeField] DanceBarController danceBarController;

    public void Activate(bool activation)
    {
        if(activation)
        {
            danceBarController.Show(currentState);
            FlowFeedbackController.Instance?.Show();
        }
        else
        {
            danceBarController.Hide();
            FlowFeedbackController.Instance?.Hide();
        }
    }
    
    public void UpdateFlow(int value, int maxFlow, FlowState state)
    {
        currentState = state;
        isFilled = maxFlow > 0 && value == maxFlow;
        currentFlow = maxFlow > 0 ? value / (float)maxFlow : 0f;
        danceBarController.UpdateBars(currentFlow);
    }
}
