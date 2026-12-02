using UnityEngine;
using TMPro;
using System.Collections;
using UnityEngine.UI;
using System;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public AudioSource audio;
    [SerializeField] private AudioClip fail1;
    [SerializeField] private AudioClip fail2;
    [SerializeField] private AudioClip success;
    public TextMeshProUGUI timerText;
    public TextMeshProUGUI phaseText;
    [SerializeField] private TextMeshProUGUI dayText;
    [SerializeField] private TextMeshProUGUI moneyText;
    [SerializeField] private TextMeshProUGUI ordersFilledText;
    [SerializeField] private Slider clockSlider;
    private int totalTime = GlobalVariables.shoppingTime;
    private int timeRemaining;
    private bool isTransitioning = false;
    private int ingredient1Count;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

        timeRemaining = totalTime;
        if (clockSlider == null)
        {
            clockSlider = GetComponent<Slider>();
        }
        if (clockSlider != null)
        {
            clockSlider.maxValue = totalTime;
            clockSlider.value = timeRemaining;
        }


        StartCoroutine(Countdown());
    }

    // Update is called once per frame
    void Update()
    {
        
        if (GlobalVariables.currentPhase == Phases.Groceries)
        {
            clockMove();
            if (backgroundMusicScript.instance != null) //if the music is playing 
            {
                backgroundMusicScript.instance.StopMusic(); //stop the music
            }
        }
        else
        {
            if(phaseText != null)
            {
                if(GlobalVariables.currentPhase == Phases.TakingOrders)
                {
                    phaseText.text = "Current Phase: Taking Orders";
                }
                else
                {
                    phaseText.text = "Current Phase: " + GlobalVariables.currentPhase.ToString();
                }
            }
            if (dayText != null)
            {
                int daysLeft = GlobalVariables.DaysUntilRent();
                if (daysLeft == 7)
                {
                    dayText.text = "Day " + GlobalVariables.day + " : Rent due tonight!";
                }
                else if (daysLeft == 1)
                {
                    dayText.text = "Day " + GlobalVariables.day + " : Rent due tomorrow";
                }
                else
                {
                    dayText.text = "Day " + GlobalVariables.day + " : Rent due in " + daysLeft + " days";
                }
            }
            if (moneyText != null)
            {
                moneyText.text = "Gold: " + GlobalVariables.money + " / " + GlobalVariables.RentDue();
            }
            if(ordersFilledText != null)
            {
                ordersFilledText.text = "Orders Filled: " + GlobalVariables.ordersFilled;
            }
        }
        if (!isTransitioning && IngredientStock.HasEverything() && GlobalVariables.currentPhase == Phases.Groceries)
        {
            StartCoroutine(CompleteGroceriesPhase());
        }
    }



    IEnumerator Countdown()
    {
        
        if (timerText == null)
        {
            timerText = GetComponent<TextMeshProUGUI>();
        }
        while (timeRemaining > 0 && timerText != null && !isTransitioning)
        {
            /*if(IngredientStock.HasEverything() && GlobalVariables.currentPhase == Phases.Groceries)
            {
                GlobalVariables.Escape();
            }*/
            timeRemaining--;
            timerText.text = "Time Remaining: " + timeRemaining;
            yield return new WaitForSeconds(1);
        }
        if (timeRemaining <= 0 && !isTransitioning) //player is caught
        {
            isTransitioning = true;
    
            audio.PlayOneShot(fail1);
            //indicate that the phase is over, we can do this with text
            Debug.Log("TIMES UP");
            //wait a couple seconds
            audio.PlayOneShot(fail2);
            if (backgroundMusicScript.instance!= null) //if no music
            {
                backgroundMusicScript.instance.PlayMusic(); //play
            }

            yield return new WaitForSeconds(0.1f);
            GlobalVariables.GetCaught();
            /*GlobalVariables.currentPhase = Phases.Break;
            IngredientStock.ClearAll(); // clear all the ingredients you have
            //need to clear all the recipes that you have as well
            SceneManager.LoadScene("PastryShopScene");*/
        }
    }

    private IEnumerator CompleteGroceriesPhase()
    {
        while (timeRemaining > 0 && timerText != null && !isTransitioning)
        {
            isTransitioning = true;
            Debug.Log("YOU HAVE COLLECTED EVERYTHING YOU NEEDED");
            if (audio != null && success != null) //if there are no missing audio
            {
                audio.PlayOneShot(success); //play the success soundA
            }
            yield return new WaitForSeconds(0.1f);
            if (backgroundMusicScript.instance != null) //if no music
            {
                backgroundMusicScript.instance.PlayMusic(); //play
            }
            GlobalVariables.Escape();
            /*GlobalVariables.currentPhase = Phases.Baking;
            SceneManager.LoadScene("PastryShopScene");*/
        }
    }

    public void clockMove()
    {
        if (clockSlider == null)
        {
            clockSlider = GetComponent<Slider>();
        }
        if (clockSlider != null)
        {
            clockSlider.value = timeRemaining;
        }
    }

    



}
