using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

public class Slide : MonoBehaviour
{
    public GameObject scrollbar;
    float scroll_pos = 0;
    float[] pos;
    float velocity = 0;
    float oldPos = 0;
    int currentPage = 0;
    bool elastic = false;
    // Update is called once per frame
    void Update()
    {
        scroll_pos = scrollbar.GetComponent<Scrollbar>().value;
        pos = new float[transform.childCount];
        float distance = 1f / (pos.Length - 1f);
        for (int i = 0; i < pos.Length; i++)
        {
            pos[i] = distance * i;
        }
        if (Input.GetMouseButtonUp(0))
        {
            Debug.Log(currentPage);
            if (velocity >= 0.02f && currentPage < 2)
            {
                currentPage++;
                elastic = true;
            }
            else if (velocity <= -0.02f && currentPage > 0)
            {
                currentPage--;
                elastic = true;
            }
        }
        else if (Input.GetMouseButton(0))
        {
            velocity = (velocity + scroll_pos - oldPos) / 2;
            oldPos = scroll_pos;
        }
        else
        {
            scrollbar.GetComponent<Scrollbar>().value = Mathf.Lerp(scrollbar.GetComponent<Scrollbar>().value, pos[currentPage], 0.1f);
            if (elastic)
            {
                if (Mathf.Abs(scroll_pos - pos[currentPage]) < distance / 2)
                {
                    Debug.Log("스크롤 값 : " + scrollbar.GetComponent<Scrollbar>().value + " 목표 포지션 : " + pos[currentPage] + " 기준 거리:" + distance / 2);
                    elastic = false;
                }
                    
            }
            else if (!elastic)
            {
                for (int i = 0; i < pos.Length; i++)
                {
                    if (scroll_pos < pos[i] + (distance / 2) && scroll_pos > pos[i] - (distance / 2))
                    {
                        currentPage = i;
                        elastic = false;
                    }
                }
            }

        }
        
    }
}
