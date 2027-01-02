using UnityEngine;

public class TeddyBrains : MonoBehaviour
{
    public RandomMovement Brains;

    // Update is called once per frame
    void Update()
    {
        GameObject GM = GameObject.FindGameObjectWithTag("GameController");
        GameManeger GMs = GM.GetComponent<GameManeger>();
        if(GMs.GameState==GameManeger.GameStates.Return){
            Brains.enabled = true;
            enabled = false;
        }
    }
}
