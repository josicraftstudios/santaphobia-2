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
    public GameObject Elf;

    private GameObject[] Entetylist;

    public GameObject[] BoxesUI;

    public Image Blackout;
    private float BlackOutValue = 1;
    public TMP_Text BlackoutText;
    private FPControler Playerinfo;
    public FlashlightLightManeger Flashlight;

    public int Night;
    public AudioSource AS;
    public AudioClip StartBell;
    [SerializeField] private AudioSource chaseSource;   // immediate cut
    [SerializeField] private AudioSource normalSource;  // fades in
    private AudioClip Normsongsave;
    [SerializeField] private AudioClip chaseSong;
    public AudioClip normalSong;
    [SerializeField] private float normalFadeDuration = 1.5f;
    [SerializeField] private float targetNormalVolume = 1f;

    private bool wasChase;
    private Coroutine fadeRoutine;
    private bool chase = false;

    private void Awake()
    {
        Playerinfo = Player.GetComponent<FPControler>();
        Playerinfo.DisableControl = true;
        BlackOutValue = 1;
        Blackout.gameObject.SetActive(true);
        string bot = "Night: " + Night.ToString();
        BlackoutText.text = bot;

        chaseSource.clip = chaseSong;
        chaseSource.loop = true;
        normalSource.clip = normalSong;
        normalSource.loop = true;
        Normsongsave = normalSong;

        wasChase = chase;
        ApplyState(chase, instant: true);

    }
    void Update()
    {
        switch (GameState)
        {
            case GameStates.Open:

                normalSource.mute = true;
                chaseSource.mute = true;
                if (BlackOutValue >= 0.9999)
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

                BlackOutValue += Time.deltaTime * .5f;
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

        foreach (RandomMovement i in Enemys)
        {
            if (i.State != RandomMovement.EnemyStates.Wander && i.State!=RandomMovement.EnemyStates.Standby)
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
            i.active = true;
        }
        //
        Transform PT = Player.GetComponent<Transform>();
        PT.position = PlayerStart.position;
        PT.rotation = new Quaternion(0, -180, 0, 0);
        FPControler PI = Player.GetComponent<FPControler>();
        PI.isRunning = false;

        //Ready Game
        Night++;
        GameState = GameStates.Open;
        Playerinfo = Player.GetComponent<FPControler>();
        Playerinfo.DisableControl = true;
        normalSong = Normsongsave;
        normalSource.mute = true;
        chaseSource.mute = true;
        UpdateMusic();

        //Ready UI
        BlackOutValue = 1;
        Blackout.gameObject.SetActive(true);
        string bot = "Night: " + Night.ToString();
        BlackoutText.text = bot;
        BlackoutText.enabled = true;


    }
    private void GameStart()
    {
        normalSource.mute = false;
        chaseSource.mute = false;
        UpdateMusic();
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

        HandhelEnemys(Night);




    }

    public void UpdateMusic()
    {
        ApplyState(wasChase, instant: true);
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
            elapsed += Time.deltaTime/5;
            normalSource.volume = Mathf.Lerp(0f, targetNormalVolume, elapsed / normalFadeDuration);
            yield return null;
        }

        normalSource.volume = targetNormalVolume;
        fadeRoutine = null;
    }

    private void HandhelEnemys(int night) { 
        Entetylist = new GameObject[10];



        switch (night)
        {
            
            case 2: Entetylist[0] = Santa; break;
            case 3: Entetylist[0] = Santa; Entetylist[1] = Rudolph; break;
            case 4: Entetylist[0] = Elf; Entetylist[1] = Rudolph; break;
        }

        for(int i = 0; i < Entetylist.Length; i++)
        {
            Entetylist[i] = Instantiate(Entetylist[i], SantaSpawn.position, Quaternion.identity);
        }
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
