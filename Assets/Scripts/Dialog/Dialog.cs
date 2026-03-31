using System.Collections;
using System.Collections.Generic;
using System.ComponentModel.Design;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Dialog : MonoBehaviour
{
    bool isDialogOpen = false;
    void Update()
    {
#if UNITY_ANDROID
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            isDialogOpen = true;
            int i;
            for (i = transform.childCount - 1; i >= 0; i--)
            {
                if (i == 0 || i == 1 || i == 9) continue;
                Transform childTransform = transform.GetChild(i);
                if (childTransform.gameObject.activeSelf)
                {
                    childTransform.gameObject.SetActive(false);
                    break;
                }
            }
            for (i = transform.childCount - 1; i >= 0; i--)
            {
                Transform childTransform = transform.GetChild(i);
                if (childTransform.gameObject.activeSelf)
                {
                    return;
                }
            }
            if (i == -1)
            {
                gameObject.SetActive(false);
            }
                
        }
#endif

#if UNITY_IOS
#endif
    }
    public static Rect RectTransformToScreenSpace(RectTransform transform)
    {
        Vector2 size = Vector2.Scale(transform.rect.size, transform.lossyScale);
        return new Rect((Vector2)transform.position - (size * 0.5f), size);
    }
}
