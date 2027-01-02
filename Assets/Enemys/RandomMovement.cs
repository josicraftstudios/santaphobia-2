using UnityEngine;
using UnityEngine.AI;

public class RandomMovement : MonoBehaviour
{
    public NavMeshAgent agent;

    private GameObject[] _giftPoints;
    private GameObject Player;
    private FPControler PI;
    private Transform PT;
    private Transform T;
    public EnemyStates State=EnemyStates.Wander;

    [SerializeField] private LayerMask detectionMask;
    private float DetectionAngle = 80;

    public bool SelfLight;
    public float SpeedRun = 4;
    public float SpeedWalk = 2;
    public bool Detected;
    private float viewDistance;
    private float autoChace;
    private float Folowfor;
    public AudioSource AS;
    public AudioClip chaseStart;

    public bool Alerat = false;

    void Awake()
    {
        if (agent == null)
            agent = GetComponent<NavMeshAgent>();

        _giftPoints = GameObject.FindGameObjectsWithTag("GiftPoint");
        Player = GameObject.FindGameObjectWithTag("Player");
        PI = Player.GetComponent<FPControler>();
        PT = Player.GetComponent<Transform>();
        T = GetComponent<Transform>();
    }

    void Start()
    {
        if(State!=EnemyStates.Standby)
        PickNewDestination();
    }

    void Update()
    {

        if (Player == null) return;

        SetPlayerDetection();
        if (State!=EnemyStates.Chace && HasLineOfSight())
        {
            StartChace();
        }

        switch (State) {

            case EnemyStates.Wander:
        if (HasArrived())
        {
            PickNewDestination();
        }
                break;

            case EnemyStates.Chace:
                agent.speed = SpeedRun;
                agent.SetDestination(PT.position);
                if (!HasLineOfSight()) { State = EnemyStates.Follow; Folowfor = 1f; }
                break;

            case EnemyStates.Follow:
                agent.speed = SpeedRun;
                agent.SetDestination(PT.position);
                Folowfor -= Time.deltaTime;
                if (Folowfor<=0) { State = EnemyStates.Chack; }
                break;

            case EnemyStates.Chack:
                if (HasArrived()) { State = EnemyStates.Wander; }
                break;

            
        }
    }

    private void SetPlayerDetection()
    {
        DetectionAngle = 150;
        viewDistance = 50;
        autoChace = 10;

        FlashlightLightManeger FL = Player.GetComponentInChildren<FlashlightLightManeger>();
        if (FL.on <= 0.5)
        {
            DetectionAngle = 80;
            if (!SelfLight) { viewDistance = 20; }
            autoChace = 4;
        }

        if (PI.Runing)
        {
            autoChace = 20;
        }

    }
    public bool HasLineOfSight()
    {
        Vector3 eyeOffset= new Vector3(0f, 1.5f, 0f);
        Vector3 origin = transform.position + eyeOffset;
        Vector3 targetPoint = PT.position + eyeOffset;
        Vector3 toTarget = targetPoint - origin;

        float distance = toTarget.magnitude;
        if (distance > viewDistance) return false;

        Vector3 direction = toTarget / distance;

        // 1. Check if inside the vision cone
        float angle = Vector3.Angle(transform.forward, direction);
        if (angle > DetectionAngle && distance>autoChace) return false;

        // 2. Check obstacle LayerMask: if it collides with an obstacle, LOS is blocked
        if (Physics.Raycast(origin, direction, out RaycastHit hit, distance, detectionMask, QueryTriggerInteraction.Ignore))
        {
            return false;
        }

        // Otherwise, nothing on obstacleMask blocked the view -> chase
        return true;
    }
    public void StartChace(){
        if (Alerat)
        {
            RandomMovement[] Enemys = GameObject.FindObjectsOfType<RandomMovement>();

            foreach (RandomMovement i in Enemys)
            {
                i.State = RandomMovement.EnemyStates.Chace;
            }
        }
        AS.PlayOneShot(chaseStart);

        State=EnemyStates.Chace;
    }   

    private void PickNewDestination()
    {
        if (_giftPoints == null || _giftPoints.Length == 0) return;

        int index = Random.Range(0, _giftPoints.Length);
        agent.speed = SpeedWalk;
        agent.SetDestination(_giftPoints[index].transform.position);
    }

    private bool HasArrived()
    {
        if (agent.pathPending) return false;

        if (agent.remainingDistance <= agent.stoppingDistance)
        {
            return !agent.hasPath || agent.velocity.sqrMagnitude == 0f;
        }

        return false;
    }

    public enum EnemyStates
    {
        Wander,
        Chace,

        Follow,
        Chack,

        Standby,
    }
}