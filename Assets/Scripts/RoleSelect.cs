using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RoleSelect : MonoBehaviour
{
    public int roleIndex;
    bool itsme = false;
    Rect myrect;

    // Update is called once per frame
    void Update()
    {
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
                UserData.gameCanvas.GetComponent<Game>().SelectRole(roleIndex);
            }
        }
    }
    public static Rect RectTransformToScreenSpace(RectTransform transform)
    {
        Vector2 size = Vector2.Scale(transform.rect.size, transform.lossyScale);
        return new Rect((Vector2)transform.position - (size * 0.5f), size);
    }
}
