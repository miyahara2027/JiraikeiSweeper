using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using TMPro;

public class Info_hobar : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    public GameObject example;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    void IPointerEnterHandler.OnPointerEnter(PointerEventData eventData){
        example.SetActive(true);
    }
    void IPointerExitHandler.OnPointerExit(PointerEventData eventData){
        example.SetActive(false);
    }
}
