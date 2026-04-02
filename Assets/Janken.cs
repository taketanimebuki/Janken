using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class Janken : MonoBehaviour
{
    public Image resultImage;

    public Sprite guImage;
    public Sprite chokiImage;
    public Sprite paImage;

    private float timer = 0f;



    public TextMeshProUGUI resultText;


    private bool isRolling = false;

    private int cpuHand = -1;
    private int playerHand = -1;

    void Start()
    {
        Debug.Log("成功");
    }

    void Update()
{
    if (isRolling)
    {
        timer += Time.deltaTime;

        if (timer >= 0.1f)
        {
            ChangeRandomImage();
            timer = 0f;
            Debug.Log("1秒ごとに実行");
        }
    }
}

    public void ChangeRandomImage()
    {
        cpuHand = Random.Range(0,3);

        if (cpuHand == 0)
        resultImage.sprite = guImage;

        else if (cpuHand == 1)
        resultImage.sprite = chokiImage;

        else
        resultImage.sprite = paImage;
    }

    public void StartRoulette()
    {
        isRolling = true;
        playerHand = -1;
    }


    public void OnClickGuButton()
    {
        Debug.Log("グー");
        playerHand = 0;
        isRolling = false;
        JudgeResult();
    }

    public void OnClickChokiButton()
    {
        Debug.Log("チョキ");
        playerHand = 1;
        isRolling = false;
        JudgeResult();
    }

    public void OnClickPaButton()
    {
        Debug.Log("パー");
        playerHand = 2;
        isRolling = false;
        JudgeResult();
    }

    public void OnClickStartButton()
    {
        Debug.Log("スタートボタンが押されました");
        isRolling = true;
        ChangeRandomImage();
    }

    void JudgeResult()
    {
        if (playerHand == cpuHand)
        {
            resultText.text = "Draw";
        }

        else if(

            (playerHand == 0 && cpuHand == 1) ||
            (playerHand == 1 && cpuHand == 2) ||
            (playerHand == 2 && cpuHand == 0)
        )
        {
            resultText.text = "Win";
        }

        else
        {
            resultText.text = "Lose";
        }
    }
}
