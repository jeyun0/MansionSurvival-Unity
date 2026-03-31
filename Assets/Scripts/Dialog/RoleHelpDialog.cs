using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class RoleHelpDialog : MonoBehaviour
{
    public Button BackBtn;
    public Button CloseBtn;
    public Button emperor;
    public Button slave;
    public Button loyal;
    public Button disloyal;
    public Button prisoner;
    public Button cleaner;
    public Button clown;
    public Button trainer;
    public Scrollbar scrollbar;

    int displayRole = -1;
    int oldDisplay = -1;
    void Start()
    {
        BackBtn.onClick.AddListener(() =>
        {
            if (displayRole < 0)
            {
                transform.parent.GetChild(6).gameObject.SetActive(true);
                gameObject.SetActive(false);
            }
            else
            {
                displayRole = -1;
                transform.GetChild(2).gameObject.SetActive(true);
                transform.GetChild(3).gameObject.SetActive(true);
                transform.GetChild(4).gameObject.SetActive(false);
                transform.GetChild(5).gameObject.SetActive(false);
                transform.GetChild(6).gameObject.SetActive(false);
            }
        });
        CloseBtn.onClick.AddListener(() =>
        {
            transform.parent.gameObject.SetActive(false);
            gameObject.SetActive(false);
        });
        emperor.onClick.AddListener(() =>
        {
            transform.GetChild(2).gameObject.SetActive(false);
            transform.GetChild(3).gameObject.SetActive(false);
            transform.GetChild(4).gameObject.SetActive(true);
            transform.GetChild(5).gameObject.SetActive(true);
            transform.GetChild(6).gameObject.SetActive(true);
            displayRole = 0;
        });

        slave.onClick.AddListener(() =>
        {
            transform.GetChild(2).gameObject.SetActive(false);
            transform.GetChild(3).gameObject.SetActive(false);
            transform.GetChild(4).gameObject.SetActive(true);
            transform.GetChild(5).gameObject.SetActive(true);
            transform.GetChild(6).gameObject.SetActive(true);
            displayRole = 1;
        });

        loyal.onClick.AddListener(() =>
        {
            transform.GetChild(2).gameObject.SetActive(false);
            transform.GetChild(3).gameObject.SetActive(false);
            transform.GetChild(4).gameObject.SetActive(true);
            transform.GetChild(5).gameObject.SetActive(true);
            transform.GetChild(6).gameObject.SetActive(true);
            displayRole = 2;
        });

        disloyal.onClick.AddListener(() =>
        {
            transform.GetChild(2).gameObject.SetActive(false);
            transform.GetChild(3).gameObject.SetActive(false);
            transform.GetChild(4).gameObject.SetActive(true);
            transform.GetChild(5).gameObject.SetActive(true);
            transform.GetChild(6).gameObject.SetActive(true);
            displayRole = 3;
        });

        prisoner.onClick.AddListener(() =>
        {
            transform.GetChild(2).gameObject.SetActive(false);
            transform.GetChild(3).gameObject.SetActive(false);
            transform.GetChild(4).gameObject.SetActive(true);
            transform.GetChild(5).gameObject.SetActive(true);
            transform.GetChild(6).gameObject.SetActive(true);
            displayRole = 4;
        });

        cleaner.onClick.AddListener(() =>
        {
            transform.GetChild(2).gameObject.SetActive(false);
            transform.GetChild(3).gameObject.SetActive(false);
            transform.GetChild(4).gameObject.SetActive(true);
            transform.GetChild(5).gameObject.SetActive(true);
            transform.GetChild(6).gameObject.SetActive(true);
            displayRole = 5;
        });

        clown.onClick.AddListener(() =>
        {
            transform.GetChild(2).gameObject.SetActive(false);
            transform.GetChild(3).gameObject.SetActive(false);
            transform.GetChild(4).gameObject.SetActive(true);
            transform.GetChild(5).gameObject.SetActive(true);
            transform.GetChild(6).gameObject.SetActive(true);
            displayRole = 6;
        });

        trainer.onClick.AddListener(() =>
        {
            transform.GetChild(2).gameObject.SetActive(false);
            transform.GetChild(3).gameObject.SetActive(false);
            transform.GetChild(4).gameObject.SetActive(true);
            transform.GetChild(5).gameObject.SetActive(true);
            transform.GetChild(6).gameObject.SetActive(true);
            displayRole = 7;
        });
    }

    void Update()
    {
        if (displayRole > -1 && oldDisplay != displayRole)
        {
            oldDisplay = displayRole;

            transform.GetChild(4).GetComponent<UnityEngine.UI.Image>().sprite = Resources.Load<Sprite>("Sprites/Role/" + UserData.GetRoleSpriteName(displayRole));
            transform.GetChild(5).GetComponent<Text>().text = UserData.GetRoleName(displayRole);
            transform.GetChild(6).GetComponent<Text>().text = roleDescription(displayRole);
        }
    }

    string roleDescription(int role)
    {
        if (role == 0)
            return "승리조건 : 생존\n패배조건 : 패배\n\n-특수효과-\n[갈증2]사살하지 않은 라운드가 2회시 사망";
        else if (role == 1)
            return "승리조건 : 황제의 사망\n패배조건 : 황제의 생존\n\n-특수효과-\n[탐색]게임 시작 시 한 명의 역할을 알 수 있다\n[반란]황제를 공격하면 계층을 무시하고 사살";
        else if (role == 2)
            return "승리조건 : 황제의 생존\n패배조건 : 황제의 사망\n\n-특수효과-\n[탐색]게임 시작 시 한 명의 역할을 알 수 있다\n[조사]내가 공격한 사람의 역할을 알 수 있다";
        else if (role == 3)
            return "승리조건 : 생존+충신의 사망\n패배조건 : 사망 또는 충신의 생존\n\n-특수효과-\n[갈증3]사살하지 않은 라운드가 3회시 사망\n[탐색]게임 시작 시 한 명의 역할을 알 수 있다\n[정변]충신을 공격하면 이번 라운드에서\n다른 사람의 공격으로 죽지 않는다";
        else if (role == 4)
            return "승리조건 : 3인 이하 생존\n패배조건 : 4인 이상 생존\n\n-특수효과-\n[갈증2]사살하지 않은 라운드가 2회시 사망";
        else if (role == 5)
            return "승리조건 : 4인 이상 생존\n패배조건 : 3인 이하 생존\n\n-특수효과-\n[청소]내가 공격한 사람은 이번 라운드에서\n나와 다른 사람의 공격으로 죽지 않는다";
        else if (role == 6)
            return "승리조건 : 생존\n패배조건 : 사망\n\n-특수효과-\n[각광]내 방에 4명 이상 있으면\n이번 라운드에서 죽지 않는다\n[분장]게임 시작 시 참여 중인 역할 하나를 선택한다\n다른 사람이 내 역할을 확인하면 그 역할로 공개된다";
        else if (role == 7)
            return "승리조건 : '애완견'의 생존\n패배조건 : '애완견'의 사망\n\n-특수효과-\n[조련]게임 시작 시 한 명을 '애완견'으로 한다\n'애완견'의 역할을 알 수 있다\n'애완견'의 공격으로 죽지 않는다\n살아있는 한 '애완견'은 나와 같은 방으로 이동한다";
        else return "뭘봐";
    }

    public void SetEpisode(int ep)
    {
        if (ep == 0)
            scrollbar.value = 0;
        else
            scrollbar.value = (UserData.episode - 1) * 1f / 1f;

        if (!SceneManager.GetActiveScene().name.Equals("GameScene"))
        {
            transform.GetChild(2).gameObject.SetActive(false);
        }
        else
        {
            transform.GetChild(2).GetComponent<Text>().text = "현재 게임 에피소드는 \"" + UserData.GetEpisodeName(ep) + "\" 입니다";
        }
    }
}
