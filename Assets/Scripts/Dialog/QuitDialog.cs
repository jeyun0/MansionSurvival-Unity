using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class QuitDialog : MonoBehaviour
{
    public Button confirm;
    public Button decline;
    // Update is called once per frame
    void Update()
    {
        decline.onClick.AddListener(() =>
        {
            transform.parent.gameObject.SetActive(false);
            gameObject.SetActive(false);
        });
    }
}
