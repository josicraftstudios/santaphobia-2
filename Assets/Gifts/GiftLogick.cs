using UnityEngine;

public class GiftLogick : MonoBehaviour
{
    private float Timer = 4f;
    private Transform trans;
    private Vector3 StartPos;
    private bool Ruffleing;

    private void Awake()
    {
        trans = gameObject.GetComponent<Transform>();
        StartPos = trans.position;
    }
    private void Update()
    {
        if (Ruffleing)
        {
            Timer -= Time.deltaTime;
            if (Timer <= 0) { Destroy(gameObject); }
            float rn = 4f - Timer;
            Vector3 Shake = new Vector3(Random.Range(-rn, rn), Random.Range(-rn, rn), Random.Range(-rn, rn));
            trans.position = StartPos+Shake/100+new Vector3(0,rn/4,0);
        }
        else
        {

        }
    }
    public void StartRuffeling()
    {
        Debug.Log("Player Interact with Gift");
        Ruffleing =true;
    }

    public void StopRuffeling()
    {
        Timer = 4f;
        Ruffleing = false;
        trans.position = StartPos;
    }
}
