using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
using JetBrains.Annotations;

public class EndGameController : MonoBehaviour
{
    [SerializeField] private TMP_Text text;
    [SerializeField] private float initialDelay = 1f;
    private float inputTime;
    private string turns = GameData.turnsPassed.ToString();

    private void Start()
    {   
        inputTime = Time.time + initialDelay;
        text.text = $"Sua aventura durtou {turns} turnos";
    }

    private void Update()
    {
        if (Time.time < inputTime) return;

        if (Input.anyKeyDown) SceneManager.LoadScene((int)GameData.SceneEnum.TITLE);
    }
}
