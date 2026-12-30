using UnityEngine;

public class Bed : MonoBehaviour
{

    public bool On;
    public GameManeger GM;

    public void ValidateParking()
    {
        On = true;
    }

    public void zzz()
    {
        Debug.Log("Player Interact with Bed");
        if (On)
        {
            Debug.Log("Player Interact with Bed slep now");
            GM.GameState = GameManeger.GameStates.Sleep;
        }
    }
}
