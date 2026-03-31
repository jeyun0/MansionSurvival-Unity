using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ExpectDialog : MonoBehaviour
{
    int expectUser = -1;
    public Text title;
    public Button[] roles;
    public Button unknown;
    public GameObject Hierarchy1;
    public GameObject Hierarchy2;
    public GameObject Hierarchy3;
    public GameObject Hierarchy4;

    float h1_y = 0;
    float h2_y = 0;
    float h3_y = 0;
    float h4_y = 0;
    Game game;

    void Update()
    {
        if (expectUser != UserData.expectUser)
        {
            expectUser = UserData.expectUser;
            if (UserData.roomUsers.ContainsKey(UserData.expectUser))
            {
                title.text = UserData.roomUsers[UserData.expectUser].nick + " 님의 역할 예상";
            }
        }
    }
    public void SetUpExpectDialog()
    {
        h1_y = Hierarchy1.GetComponent<RectTransform>().anchoredPosition.y;
        h2_y = Hierarchy2.GetComponent<RectTransform>().anchoredPosition.y;
        h3_y = Hierarchy3.GetComponent<RectTransform>().anchoredPosition.y;
        h4_y = Hierarchy4.GetComponent<RectTransform>().anchoredPosition.y;
        game = UserData.gameCanvas.GetComponent<Game>();

        int[] gradeNum = new int[4] { 0, 0, 0, 0 }; // 순서대로 1계층, 2, 3, 4
        int[] gradeX = new int[4] { 0, 0, 0, 0 };

        for (int i = 0; i < 8; i++)
        {
            switch (UserData.assignedRoles[i])
            {
                case Role.Emperor:
                    gradeNum[0]++;
                    break;
                case Role.Slave:
                    gradeNum[3]++;
                    break;
                case Role.Loyal:
                    gradeNum[2]++;
                    break;
                case Role.Disloyal:
                    gradeNum[1]++;
                    break;
                case Role.Prisoner:
                    gradeNum[1]++;
                    break;
                case Role.Cleaner:
                    gradeNum[2]++;
                    break;
                case Role.Clown:
                    gradeNum[3]++;
                    break;
                case Role.Trainer:
                    gradeNum[2]++;
                    break;
            }
        }
        for (int i = 0; i < 4; i++)
        {
            if (gradeNum[i] == 1)
                gradeX[i] = 0;
            else if (gradeNum[i] == 2)
                gradeX[i] = -90;
            else if (gradeNum[i] == 3)
                gradeX[i] = -180;
            else if (gradeNum[i] == 4)
                gradeX[i] = -270;
        }
        for (int i = 0; i < 8; i++)
        {
            float y = 0;
            switch (UserData.GetRoleGrade(UserData.assignedRoles[i]))
            {
                case 1:
                    y = h1_y;
                    break;
                case 2:
                    y = h2_y;
                    break;
                case 3:
                    y = h3_y;
                    break;
                case 4:
                    y = h4_y;
                    break;
            }
            roles[i].image.sprite = Resources.Load<Sprite>("Sprites/Role/" + UserData.GetRoleSpriteName(UserData.assignedRoles[i]));
            roles[i].transform.GetChild(0).GetComponent<Text>().text = UserData.GetRoleName(UserData.assignedRoles[i]);
            roles[i].onClick.RemoveAllListeners();
            roles[i].GetComponent<RectTransform>().anchoredPosition = new Vector2(gradeX[UserData.GetRoleGrade(UserData.assignedRoles[i]) - 1], y);
            gradeX[UserData.GetRoleGrade(UserData.assignedRoles[i]) - 1] += 180;
        }
        unknown.onClick.RemoveAllListeners();

        roles[0].onClick.AddListener(() =>
        {
            game.SetExpectation(UserData.assignedRoles[0]);
        });
        roles[1].onClick.AddListener(() =>
        {
            game.SetExpectation(UserData.assignedRoles[1]);
        });
        roles[2].onClick.AddListener(() =>
        {
            game.SetExpectation(UserData.assignedRoles[2]);
        });
        roles[3].onClick.AddListener(() =>
        {
            game.SetExpectation(UserData.assignedRoles[3]);
        });
        roles[4].onClick.AddListener(() =>
        {
            game.SetExpectation(UserData.assignedRoles[4]);
        });
        roles[5].onClick.AddListener(() =>
        {
            game.SetExpectation(UserData.assignedRoles[5]);
        });
        roles[6].onClick.AddListener(() =>
        {
            game.SetExpectation(UserData.assignedRoles[6]);
        });
        roles[7].onClick.AddListener(() =>
        {
            game.SetExpectation(UserData.assignedRoles[7]);
        });
        unknown.onClick.AddListener(() =>
        {
            game.SetExpectation(-1);
        });
    }
}
