using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEditor;

public class GameManeger : MonoBehaviour
{
    [Header("stuff")]
    public GameStates GameState = GameStates.Open;
    public Bed bed;
    public Door beddoor;
    public GameObject Gifts;
    public GameObject Player;


    public Transform PlayerStart;

    [Header("Santa")]

    public GameObject Santa;
    public Transform SantaSpawn;

    public GameObject Rudolph;

    private GameObject[] Entetylist;

    public GameObject[] BoxesUI;

    public Image Blackout;
    private float BlackOutValue=1;
    public TMP_Text BlackoutText;
    private FPControler Playerinfo;
    public FlashlightLightManeger Flashlight;

    public int Night;
    public AudioSource AS;
    public AudioClip StartBell;
    [SerializeField] private AudioSource chaseSource;   // immediate cut
    [SerializeField] private AudioSource normalSource;  // fades in
    [SerializeField] private AudioClip chaseSong;
    [SerializeField] private AudioClip normalSong;
    [SerializeField] private float normalFadeDuration = 1.5f;
    [SerializeField] private float targetNormalVolume = 1f;

    private bool wasChase;
    private Coroutine fadeRoutine;
    private bool chase = false;

    private void Awake()
    {
        Playerinfo = Player.GetComponent<FPControler>();
        Playerinfo.DisableControl = true;
        BlackOutValue=1;
        Blackout.gameObject.SetActive(true);
        string bot = "Night: "+Night.ToString();
        BlackoutText.text = bot;

        chaseSource.clip = chaseSong;
        chaseSource.loop = true;
        normalSource.clip = normalSong;
        normalSource.loop = true;

        wasChase = chase;
        ApplyState(chase, instant: true);
    }
    void Update()
    {
        switch (GameState)
        {
            case GameStates.Open:

                if (BlackOutValue >= 1)
                {
                    AS.PlayOneShot(StartBell);
                }
                BlackOutValue -= Time.deltaTime;
                Blackout.canvasRenderer.SetAlpha(BlackOutValue);
                
                if (BlackOutValue <= 0)
                {
                    GameState = GameStates.Start;
                    BlackoutText.enabled = false;
                    Playerinfo.DisableControl = false;
                }

                break;
            case GameStates.Start:
                if (beddoor.Open)
                {
                    GameState = GameStates.Look;
                    GameStart();
                }
            break;

            case GameStates.Look:
                GameObject[] taggedObjects = GameObject.FindGameObjectsWithTag("Gift");
                int count = taggedObjects.Length;

                switch (count)
                {
                    case 2:
                        BoxesUI[2].active = false;
                        break;
                    case 1:
                        BoxesUI[1].active = false;
                        break;
                    case 0:
                        BoxesUI[0].active = false;
                        break;
                }

                if (count <= 0)
                {
                    GameState = GameStates.Return;
                    bed.ValidateParking();
                }
                break;

            case GameStates.Sleep:
                foreach (GameObject i in Entetylist)
                {
                    Destroy(i);
                }

                Playerinfo.DisableControl = true;

                BlackOutValue += Time.deltaTime*.5f;
                Blackout.canvasRenderer.SetAlpha(BlackOutValue);
                if (BlackOutValue >= 1)
                {
                    GameState = GameStates.End;
                }

                break;

            case GameStates.End:

                startNextNight();

                break;

        }

        chase = false;
        RandomMovement[] Enemys = GameObject.FindObjectsOfType<RandomMovement>();

        foreach(RandomMovement i in Enemys)
        {
            if (i.State != RandomMovement.EnemyStates.Wander)
            {
                chase = true;
            }
        }

        if (chase == wasChase)
            return;

        wasChase = chase;
        ApplyState(chase, instant: false);

    }

    private void startNextNight()
    {
        //SET World
        if (beddoor.Open)
        {
            beddoor.DoorDoDoorStuff();
        }
        Flashlight.Power = 100;
        Flashlight.UsePower = false;
        Flashlight.on = 1;
        Flashlight.PlayerInput = true;

        foreach (GameObject i in BoxesUI)
        {
            i.active= true;
        }
        //
        Transform PT = Player.GetComponent<Transform>();
        PT.position=PlayerStart.position;
        PT.rotation = new Quaternion(0, -180, 0, 0);
        FPControler PI = Player.GetComponent<FPControler>();
        PI.isRunning = false;

        //Ready Game
        Night++;
        GameState = GameStates.Open;
        Playerinfo = Player.GetComponent<FPControler>();
        Playerinfo.DisableControl = true;

        //Ready UI
        BlackOutValue = 1;
        Blackout.gameObject.SetActive(true);
        string bot = "Night: " + Night.ToString();
        BlackoutText.text = bot;
        BlackoutText.enabled = true;


    }
    private void GameStart()
    {
        GameObject[] taggedObjects = GameObject.FindGameObjectsWithTag("GiftPoint");
        for (int i = 0; i < 3; i++)
        {
            int j;
            do
            {
                j = Random.Range(0, taggedObjects.Length);
            } while (taggedObjects[j] == gameObject);

            Transform point = taggedObjects[j].GetComponent<Transform>() as Transform;
            Instantiate(Gifts, point.position, Quaternion.identity);
            taggedObjects[j] = gameObject;


        }
        Flashlight.UsePower = true;

        Entetylist = new GameObject[10];

        if (Night >= 1)
        {
            Entetylist[0] = Instantiate(Santa, SantaSpawn.position, Quaternion.identity) ;
        }
        if (Night >= 2)
        {
            Entetylist[1] = Instantiate(Rudolph, SantaSpawn.position+new Vector3(0,2,0), Quaternion.identity);
        }
        
        
        
    }

    private void ApplyState(bool isChase, bool instant)
    {
        if (fadeRoutine != null)
        {
            StopCoroutine(fadeRoutine);
            fadeRoutine = null;
        }

        if (isChase)
        {
            normalSource.Stop();
            normalSource.volume = 0f;

            chaseSource.clip = chaseSong;
            chaseSource.timeSamples = 0;
            chaseSource.volume = targetNormalVolume;
            chaseSource.Play();
        }
        else
        {
            chaseSource.Stop();
            chaseSource.volume = 0f;

            normalSource.clip = normalSong;
            normalSource.timeSamples = 0;

            if (instant)
            {
                normalSource.volume = targetNormalVolume;
                normalSource.Play();
            }
            else
            {
                normalSource.volume = 0f;
                normalSource.Play();
                fadeRoutine = StartCoroutine(FadeInNormal());
            }
        }
    }

    private System.Collections.IEnumerator FadeInNormal()
    {
        float elapsed = 0f;

        while (elapsed < normalFadeDuration)
        {
            elapsed += Time.deltaTime;
            normalSource.volume = Mathf.Lerp(0f, targetNormalVolume, elapsed / normalFadeDuration);
            yield return null;
        }

        normalSource.volume = targetNormalVolume;
        fadeRoutine = null;
    }

    public enum GameStates
    {
        Start,
        Hunt,
        Look,
        Return,
        Sleep,
        End,
        Open,
    }
}
