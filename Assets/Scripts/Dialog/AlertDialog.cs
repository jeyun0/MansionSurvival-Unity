using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class AlertDialog : MonoBehaviour
{
    // Start is called before the first frame update
    public Button confirm;
    void Start()
    {
        confirm.onClick.AddListener(() =>
        {
            int i;
            for (i = UserData.dialogCanvas.transform.GetChild(0).childCount - 1; i >= 0; i--)
            {
                Transform childTransform = UserData.dialogCanvas.transform.GetChild(0).GetChild(i);
                if (childTransform.gameObject.activeSelf)
                {
                    break;
                }
            }
            if (i == -1)
            {
                transform.parent.gameObject.SetActive(false);
            }
            gameObject.SetActive(false);
        });
    }
}
