using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using Firebase.Auth;
using GooglePlayGames;
using GooglePlayGames.BasicApi;
using Newtonsoft.Json.Linq;
using UnityEngine.SceneManagement;

public class Login : MonoBehaviour
{
    public GameObject sockObject;
    public InputField nickInput;
    public Button nickButton;
    public GameObject dialog;
    public TextAsset item;
    FirebaseAuth auth;
    TCPSocket socket;
    bool loginRequested = false;


    
    // Start is called before the first frame update
    void Start()
    {
        auth = FirebaseAuth.DefaultInstance;
        socket = sockObject.GetComponent<TCPSocket>();
        UserData.dialogCanvas = dialog;

        nickButton.onClick.AddListener(() => { Register(nickInput.text); });

        StartCoroutine(loadDataAndConnection());
    }
    public void GoogleLoginBtnOnClick()
    {
#if UNITY_EDITOR
        socket.Send(Packet.Login("abcd"));
#else
        GooglePlayServiceInitialize();

        Social.localUser.Authenticate(success =>
        {
            if (success == false) return;

            StartCoroutine(coLogin());
        });
#endif
        /*        

         */
    }
    IEnumerator loadDataAndConnection()
    {
        yield return null;

        ItemList.LoadItem();

        socket.Connect();
    }
    void GooglePlayServiceInitialize()
    {
        PlayGamesClientConfiguration config = new PlayGamesClientConfiguration.Builder()
            .RequestIdToken()
            .Build();

        PlayGamesPlatform.InitializeInstance(config);
        PlayGamesPlatform.DebugLogEnabled = true;
        PlayGamesPlatform.Activate();
    }

    IEnumerator coLogin()
    {
        while (System.String.IsNullOrEmpty(((PlayGamesLocalUser)Social.localUser).GetIdToken()))
            yield return null;

        string idToken = ((PlayGamesLocalUser)Social.localUser).GetIdToken();
        string accessToken = null;

        Credential credential = GoogleAuthProvider.GetCredential(idToken, accessToken);
        auth.SignInWithCredentialAsync(credential).ContinueWith(task => {
            if (task.IsCanceled)
            {
                Debug.LogError("SignInWithCredentialAsync was canceled.");
                return;
            }
            if (task.IsFaulted)
            {
                Debug.LogError("SignInWithCredentialAsync encountered an error: " + task.Exception);
                return;
            }

            FirebaseUser newUser = task.Result;
            Debug.LogFormat("User signed in successfully: {0} ({1})",
                newUser.DisplayName, newUser.UserId);

            
            if (!loginRequested)
            {
                socket.Send(Packet.Login(newUser.UserId));
                loginRequested = true;
            }
                

        });
    }

    public void Register(string nick)
    {
        if (nick.Length >= 2 && nick.Length <= 10)
        {
            // 닉네임 제출
            UserData.dialogCanvas.transform.GetChild(0).gameObject.SetActive(false);
            UserData.dialogCanvas.transform.GetChild(0).transform.GetChild(0).gameObject.SetActive(false);

            socket.Send(Packet.Register(nick));

        }
        else
        {
            PopUpSystem.PopUpAlert("닉네임은 2자 이상, 10자 이하로\n설정해주세요.");
        }
    }
}
