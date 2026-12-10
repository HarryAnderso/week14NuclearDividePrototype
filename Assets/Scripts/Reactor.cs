using System;
using UnityEngine;
using UnityEngine.UI;

public class Reactor : MonoBehaviour
{
    public enum ReactorState
    {
        Heat_Increase,
        Heat_Decrease,
        Power_Increase,
        Power_Decrease,
        Stability_Increase,
        Stability_Decrease,

        Stable,

    };

    float t;
    public Slider heatSlider;
    public Slider powerSlider;
    public Slider stabilitySlider;
    public ReactorState reactorState;

    public string ReactorCode;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        heatSlider = GameObject.Find("Heat Gauge").GetComponent<Slider>();
        powerSlider = GameObject.Find("Energy Gauge").GetComponent<Slider>();
        stabilitySlider = GameObject.Find("Stability Gauge").GetComponent<Slider>();

        reactorState = GetRandomEnum<ReactorState>();
        if(reactorState == ReactorState.Stable)
        {
            reactorState = GetRandomEnum<ReactorState>();
        }
    }

    // Update is called once per frame
    void Update()
    {
        switch(reactorState)
        {
            case ReactorState.Heat_Increase:
                heatSlider.value += 0.05f * Time.deltaTime;
                break;
            case ReactorState.Heat_Decrease:
                heatSlider.value -= 0.05f * Time.deltaTime;
                break;
            case ReactorState.Power_Increase:
                powerSlider.value += 0.05f * Time.deltaTime;
                break;
            case ReactorState.Power_Decrease:
                powerSlider.value -= 0.05f  * Time.deltaTime;
                break;
            case ReactorState.Stability_Increase:
                stabilitySlider.value += 0.05f * Time.deltaTime;
                break;
            case ReactorState.Stability_Decrease:
                stabilitySlider.value -= 0.05f * Time.deltaTime;
                break;
        }

        if(reactorState == ReactorState.Stable)
        {
            t += Time.deltaTime;
            if (t >= 5f)
            {
                reactorState = GetRandomEnum<ReactorState>();
                t = 0;
            }
        }

    }

    public static T GetRandomEnum<T>() where T : System.Enum
    {
        Array Values = Enum.GetValues(typeof(T));
        int randomIndex = UnityEngine.Random.Range(0, Values.Length);
        return (T)Values.GetValue(randomIndex);
    }
   
}
