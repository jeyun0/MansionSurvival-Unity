using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UserSelect : MonoBehaviour
{
    public int pick;
    bool itsme = false;
    Rect myrect;

    void Update()
    {/*
        if (Input.touchCount > 0)
        {
            Touch touch = Input.GetTouch(0);
            if (touch.phase == TouchPhase.Began)
            {
                itsme = true;

            }
            else if (touch.phase == TouchPhase.Ended && itsme)
            {
                Rect rect = this.GetComponent<RectTransform>().rect;
                if (rect.Contains(touch.position))
                {
                    GameObject.Find("GameCanvas").GetComponent<Game>().SelectUser(pick);
                }
            }
            else
            {
                itsme = false;
            }
        }
        */

        if (Input.GetMouseButtonDown(0))
        {
            myrect = RectTransformToScreenSpace(transform.GetComponent<RectTransform>());
            if (myrect.Contains(Input.mousePosition))
                itsme = true;
        }
        else if (itsme && Input.GetMouseButtonUp(0))
        {
            if (myrect.Contains(Input.mousePosition))
            {
                UserData.gameCanvas.GetComponent<Game>().SelectUser(pick);    
            }
        }
    }

    public static Rect RectTransformToScreenSpace(RectTransform transform)
    {
        Vector2 size = Vector2.Scale(transform.rect.size, transform.lossyScale);
        return new Rect((Vector2)transform.position - (size * 0.5f), size);
    }
}
