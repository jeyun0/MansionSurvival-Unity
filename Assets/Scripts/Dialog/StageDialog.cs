using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class StageDialog : MonoBehaviour
{
    int expectRound = 0;
    int expectUser = -1;
    public Text title;
    public Button bed;
    public Button study;
    public Button bath;
    public Button unknown;
    Game game;

    void Update()
    {
        if (expectUser != UserData.expectUser)
        {
            expectUser = UserData.expectUser;
            if (UserData.roomUsers.ContainsKey(UserData.expectUser))
            {
                title.text = UserData.roomUsers[UserData.expectUser].nick + " 님의 " + UserData.expectRound.ToString() + "라운드 방은?";
            }
            game = UserData.gameCanvas.GetComponent<Game>();
            bed.onClick.RemoveAllListeners();
            study.onClick.RemoveAllListeners();
            bath.onClick.RemoveAllListeners();
            unknown.onClick.RemoveAllListeners();

            bed.onClick.AddListener(() =>
            {
                game.SetExpectStage(1);
            });
            study.onClick.AddListener(() =>
            {
                game.SetExpectStage(2);
            });
            bath.onClick.AddListener(() =>
            {
                game.SetExpectStage(3);
            });
            unknown.onClick.AddListener(() =>
            {
                game.SetExpectStage(0);
            });
        }
        if (expectRound != UserData.expectRound)
        {
            expectRound = UserData.expectRound;
            if (UserData.roomUsers.ContainsKey(UserData.expectUser))
            {
                title.text = UserData.roomUsers[UserData.expectUser].nick + " 님의 " + UserData.expectRound.ToString() + "라운드 방은?";
            }
            game = UserData.gameCanvas.GetComponent<Game>();
            bed.onClick.RemoveAllListeners();
            study.onClick.RemoveAllListeners();
            bath.onClick.RemoveAllListeners();
            unknown.onClick.RemoveAllListeners();

            bed.onClick.AddListener(() =>
            {
                game.SetExpectStage(1);
            });
            study.onClick.AddListener(() =>
            {
                game.SetExpectStage(2);
            });
            bath.onClick.AddListener(() =>
            {
                game.SetExpectStage(3);
            });
            unknown.onClick.AddListener(() =>
            {
                game.SetExpectStage(0);
            });
        }
    }

    public void SetUp()
    {

    }
    
}
