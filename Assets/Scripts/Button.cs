using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using DG.Tweening;
using TMPro;
// using Unity.VisualScripting;
using UnityEngine.UI;
// using System.Linq;

public class Button : MonoBehaviour, IPointerClickHandler, IPointerDownHandler, IPointerUpHandler, IPointerEnterHandler, IPointerExitHandler
{
    public float size_hobar;
    public bool isClicked = false;
    public bool isActive = true;
    public bool isFlip;

    private float locktime = 0.1f;
    private float timer = 0;
    private bool isCount = false;
    private Image img;
    private TextMeshProUGUI txt;
    private Outline outline;

    private Color col_pin;
    private Color col_pin_dark;


    // Start is called before the first frame update
    void Start()
    {
        ColorUtility.TryParseHtmlString("#fc9db8", out col_pin);
        ColorUtility.TryParseHtmlString("#4d2f38", out col_pin_dark);
        if(isFlip){
            txt = this.transform.GetComponentInChildren<TextMeshProUGUI>();
            img = this.transform.GetComponent<Image>();
            outline = this.transform.GetComponent<Outline>();
        }
    }

    void OnEnable(){
        if(isFlip){
            if(txt != null)txt.color = col_pin_dark;
            if(img != null)img.color = col_pin;
            if(outline != null)outline.effectColor = new Color(col_pin_dark.r, col_pin_dark.g, col_pin_dark.b, 0.6f);
        }
        isActive = true;
        isClicked = false;
        timer = 0;
        isCount = false;
        transform.localScale = new Vector3(1f,1f,1f);
    }

    // Update is called once per frame
    void Update()
    {
        if(isCount){
            timer += Time.deltaTime;
            if(timer > locktime){
                isActive = true;
            }
        }
    }

    void LateUpdate(){
        isClicked = false;
    }

    void IPointerDownHandler.OnPointerDown(PointerEventData eventData)
    {
        // ボタンが押される
    }
    void IPointerUpHandler.OnPointerUp(PointerEventData eventData)
    {
        // ボタンが離される
    }
    void IPointerClickHandler.OnPointerClick(PointerEventData eventData)
    {
        // ボタンが押され、その後ドラッグ操作が入ることなくボタンが離される
        if(isActive){
            isCount = true;
            timer = 0;
            isClicked = true;
        }
        isActive = false;
    }
    void IPointerEnterHandler.OnPointerEnter(PointerEventData eventData){
        if(isFlip){
            img.DOColor(col_pin_dark, 0.15f);
            txt.DOColor(col_pin, 0.15f);
        }
        transform.DOScale(new Vector3(size_hobar,size_hobar,1), 0.15f);
    }
    void IPointerExitHandler.OnPointerExit(PointerEventData eventData){
        if(isFlip){
            img.DOColor(col_pin, 0.15f);
            txt.DOColor(col_pin_dark, 0.15f);
        }
        transform.DOScale(new Vector3(1f,1f,1), 0.15f);
    }
}
