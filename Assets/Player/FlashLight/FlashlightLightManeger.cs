using Unity.VisualScripting;
using UnityEngine;

public class FlashlightLightManeger : MonoBehaviour
{
    public Light light;
    public bool PlayerInput;

    public AudioClip soundON;
    public AudioClip soundOFF;

    public AudioClip soundMiss;
    public AudioSource audiosource;
    public float Power = 100;
    public bool UsePower;

    private float Int=5;
    private float Timer;
    public float on=1;

    public AudioClip PowerlessMusic;
    public GameManeger GM;

    private void Update()
    {

        if (Power <= 0 && GM.normalSong != PowerlessMusic)
        {
            GM.normalSong = PowerlessMusic;
            GM.UpdateMusic();
        }

        light=GetComponentInChildren<Light>();
        if ( on>0 && Power > 0 )
        {
            float outint = Int;
            if (Power > 80)
            {
                outint = 6;
            }
            else if(Power<50){
                outint = 4;
                Timer+=Time.deltaTime;
                if (Timer >= 0.1)
                {
                    Timer = 0;
                    if (Random.Range(-3, 13) > Power)
                    {
                        outint = .5f;
                        audiosource.PlayOneShot(soundMiss);
                    }
                }
            }

            light.intensity = outint / (5*3)+ on*(outint/5 * 2);
            if(UsePower)
            Power -= Time.deltaTime;
        }
        else
        {
            light.intensity = 0;
        }
        if (!PlayerInput&&on>0)
        {
            on -= Time.deltaTime*2;
        }
    }

    public void Playerupdate()
    {


            PlayerInput = !PlayerInput;
            on = 1;
            audiosource.Stop();
            if (PlayerInput)
            {
                audiosource.PlayOneShot(soundON, .5f);
            }
            else
            {
                audiosource.PlayOneShot(soundOFF, .5f);
            }

        
    }
}
