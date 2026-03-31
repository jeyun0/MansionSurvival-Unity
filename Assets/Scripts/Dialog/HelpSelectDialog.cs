using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class HelpSelectDialog : MonoBehaviour
{
    public Button GameHelpBtn;
    public Button RoleHelpBtn;
    public Button CloseBtn;
    void Start()
    {
        GameHelpBtn.onClick.AddListener(() =>
        {
            transform.parent.GetChild(7).gameObject.SetActive(true);
            gameObject.SetActive(false);
        });
        RoleHelpBtn.onClick.AddListener(() =>
        {
            transform.parent.GetChild(8).gameObject.SetActive(true);
            gameObject.SetActive(false);
            if (SceneManager.GetActiveScene().name.Equals("GameScene"))
                transform.parent.GetChild(8).GetComponent<RoleHelpDialog>().SetEpisode(UserData.episode);
            else
                transform.parent.GetChild(8).GetComponent<RoleHelpDialog>().SetEpisode(0);
        });
        CloseBtn.onClick.AddListener(() =>
        {
            transform.parent.gameObject.SetActive(false);
            gameObject.SetActive(false);
        });
    }
}
