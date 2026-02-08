using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using DG.Tweening;
using UnityEngine.UI;
using TMPro;

public class Main_title : MonoBehaviour
{
    
    [SerializeField]private DDOL ddol;
    public GameObject lay_title;
    public GameObject lay_play;
    public GameObject lay_rule;
    public GameObject lay_award;
    public GameObject lay_config;

    public GameObject go_title;
    public GameObject go_Start;
    public GameObject go_Rule;
    public GameObject go_award;
    public GameObject go_Exit;
    public GameObject go_Config;
    public GameObject pl_start;
    public GameObject pl_Left;
    public GameObject pl_Right;
    public GameObject pl_difficulty;
    public GameObject pl_txt;
    public GameObject pl_title;
    public GameObject pl_heart0;
    public GameObject pl_heart1;
    public GameObject pl_heart2;
    public GameObject wall;
    public GameObject wall_heart0;
    public GameObject wall_heart1;
    public GameObject wall_heart2;

    public GameObject ru_panel;
    public GameObject ru_title;
    public GameObject aw_title;
    public GameObject co_title;

    private Button but_start;
    private Button but_left;
    private Button but_right;
    private Button but_rule;
    private Button but_award;
    private Button but_exit;
    private Button but_config;
    private Button but_ru_titile;
    private Button but_aw_titile;
    private Button but_co_titile;
    private Button but_pl_titile;
    private Button but_pl_start;


    private Color col_pin;
    private Color col_pin_dark;

    private enum State{
        title,
        play,
        rule,
        award,
        config,
    }
    [SerializeField]private State currentState = State.title;

    private int difficulty = 0;
    // Start is called before the first frame update
    void Start()
    {
        ColorUtility.TryParseHtmlString("#fc9db8", out col_pin);
        ColorUtility.TryParseHtmlString("#4d2f38", out col_pin_dark);
        ddol = GameObject.Find("DDOL").GetComponent<DDOL>();
        but_start = go_Start.GetComponent<Button>();
        but_left = pl_Left.GetComponent<Button>();
        but_right = pl_Right.GetComponent<Button>();
        but_rule = go_Rule.GetComponent<Button>();
        but_award = go_award.GetComponent<Button>();
        but_config = go_Config.GetComponent<Button>();
        but_exit = go_Exit.GetComponent<Button>();
        but_ru_titile = ru_title.GetComponent<Button>();
        but_aw_titile = aw_title.GetComponent<Button>();
        but_co_titile = co_title.GetComponent<Button>();
        but_pl_titile = pl_title.GetComponent<Button>();
        but_pl_start = pl_start.GetComponent<Button>();
        go_title.SetActive(true);
        go_title.transform.localScale = Vector3.one * 0.6f;
        go_title.transform.DOScale(1f, 1.5f);
        go_Config.SetActive(true);
        go_Config.transform.position = new Vector3(1000, 550, 0);
        go_Config.transform.DOLocalMove(new Vector3(900, 480, 0), 1.4f).SetEase(Ease.OutQuart);
        StartCoroutine(COR_ReadTitle(0f));
    }

    // Update is called once per frame
    void Update()
    {
        switch(currentState){
            case State.title:
                OutTitle();
            break;
            case State.play:
                OutPlay();
            break;
            case State.rule:
                OutRule();
            break;
            case State.award:
                OutAward();
            break;
            case State.config:
                OutConfig();
            break;
        }
    }

    void OutTitle(){
        if(but_start.isClicked){
            StartCoroutine(COR_CloseTitile(0));
            StartCoroutine(COR_ReadPlay(0.4f));
            // StartCoroutine(LoadNextSceneAsync());
        }
        if(but_rule.isClicked){
            StartCoroutine(COR_CloseTitile(0));
            StartCoroutine(COR_ReadRule(0.4f));
        }
        if(but_award.isClicked){
            StartCoroutine(COR_CloseTitile(0));
            StartCoroutine(COR_ReadAward(0.4f));
        }
        if(but_exit.isClicked){
            #if UNITY_EDITOR
                UnityEditor.EditorApplication.isPlaying = false;
            #else
                Application.Quit();
            #endif
        }
        if(but_config.isClicked){
            StartCoroutine(COR_CloseTitile(0));
            StartCoroutine(COR_ReadConfig(0.4f));
        }
    }

    void OutPlay(){
        if(but_pl_titile.isClicked){
            StartCoroutine(COR_ClosePlay(0));
            StartCoroutine(COR_ReadTitle(0.4f));
        }
        if(but_left.isClicked){
            difficulty = (difficulty + 2)%3;
            ChangeDif();
        }
        if(but_right.isClicked){
            difficulty = (difficulty + 1)%3;
            ChangeDif();
        }
        if(but_pl_start.isClicked){
            StartCoroutine(LoadNextSceneAsync());
        }
    }

    void OutRule(){
        if(but_ru_titile.isClicked){
            // Debug.Log("c");
            // CloseRule();
            StartCoroutine(COR_CloseRule(0f));
            StartCoroutine(COR_ReadTitle(0.4f));
        }
    }

    void OutAward(){
        if(but_aw_titile.isClicked){
            StartCoroutine(COR_CloseAward(0f));
            StartCoroutine(COR_ReadTitle(0.4f));
        }
    }

    void OutConfig(){
        if(but_co_titile.isClicked){
            StartCoroutine(COR_CloseConfig(0f));
            StartCoroutine(COR_ReadTitle(0.4f));
        }
        // if(but_ru_config.isClicked){
        //     CloseRule();
        //     ReadConfig();
        // }
    }

    // void ReadTitle(){
    //     currentState = State.title;
    //     lay_title.SetActive(true);
    //     go_title.SetActive(true);
    //     go_title.transform.localScale = Vector3.one * 0.6f;
    //     go_title.transform.DOScale(1f, 1.5f);
    //     StartCoroutine(Fadein(go_Start));
    //     StartCoroutine(Fadein(go_Left));
    //     StartCoroutine(Fadein(go_Right));
    //     StartCoroutine(Fadein(go_difficulty));
    //     StartCoroutine(Fadein(go_Rule));
    //     StartCoroutine(Fadein(go_award));
    //     StartCoroutine(Fadein(go_Exit));
    //     // StartCoroutine(FadeinConfig());
    //     go_Config.SetActive(false);
    //     go_Config.SetActive(true);
    //     go_Config.transform.position = new Vector3(1000, 550, 0);
    //     go_Config.transform.DOLocalMove(new Vector3(900, 480, 0), 1.4f).SetEase(Ease.OutQuart);
    // }

    IEnumerator COR_ReadTitle(float delay){
        currentState = State.title;
        // Debug.Log("b");
        yield return new WaitForSeconds(delay);
        lay_title.SetActive(true);
        lay_title.transform.localScale = new Vector3(1,1,1);
        StartCoroutine(Fadein(go_Start,0));
        // StartCoroutine(Fadein(go_Left));
        // StartCoroutine(Fadein(go_Right));
        // StartCoroutine(Fadein(go_difficulty));
        StartCoroutine(Fadein(go_Rule,0));
        StartCoroutine(Fadein(go_award,0));
        StartCoroutine(Fadein(go_Exit,0));
        // StartCoroutine(FadeinConfig());
        // go_Config.SetActive(false);
        yield return new WaitForSeconds(1.5f);
        yield break;
    }

    // void ReadRule(){
    //     currentState = State.rule;
    //     lay_rule.SetActive(true);
    // }
    IEnumerator COR_ReadPlay(float delay){
        currentState = State.play;
        // Debug.Log("a");
        yield return new WaitForSeconds(delay);
        lay_play.SetActive(true);
        lay_play.transform.localScale = new Vector3(1,1,1);
        StartCoroutine(Fadein(pl_start,0));
        yield break;
    }
    IEnumerator COR_ReadRule(float delay){
        currentState = State.rule;
        // Debug.Log("a");
        yield return new WaitForSeconds(delay);
        lay_rule.SetActive(true);
        lay_rule.transform.localScale = new Vector3(1,1,1);
        ru_panel.GetComponent<Image>().color = col_pin;
        ru_panel.GetComponentInChildren<TextMeshProUGUI>().color = Color.black;
        StartCoroutine(Fadein(ru_panel,0));
        yield break;
    }

    // void ReadAward(){
    //     currentState = State.award;
    //     lay_award.SetActive(true);
    // }
    IEnumerator COR_ReadAward(float delay){
        currentState = State.award;
        yield return new WaitForSeconds(delay);
        lay_award.SetActive(true);
        lay_award.transform.localScale = new Vector3(1,1,1);
        yield break;
    }

    // void ReadConfig(){
    //     currentState = State.config;
    //     lay_config.SetActive(true);
    // }
    IEnumerator COR_ReadConfig(float delay){
        currentState = State.config;
        yield return new WaitForSeconds(delay);
        lay_config.SetActive(true);
        lay_config.transform.localScale = new Vector3(1,1,1);
        yield break;
    }

    // void CloseTitle(){
    //     StartCoroutine(COR_CloseTitile());
    //     // WaitForSeconds(1f);
    //     // lay_title.SetActive(false);
    // }
    // void CloseRule(){
    //     lay_rule.SetActive(false);
    // }
    // void CloseAward(){
    //     lay_award.SetActive(false);
    // }
    // void CloseConfig(){
    //     lay_config.SetActive(false);
    // }

    IEnumerator COR_CloseTitile(float delay){
        yield return new WaitForSeconds(delay);
        // lay_title.transform.DOScale(new Vector3(0.2f,0.2f,1),1f);
        StartCoroutine(FadeOut(go_award,0));
        StartCoroutine(FadeOut(go_Rule,0));
        StartCoroutine(FadeOut(go_Start,0));
        StartCoroutine(FadeOut(go_Exit,0));
        yield return new WaitForSeconds(0.4f);
        lay_title.SetActive(false);
        yield break;
    }

    IEnumerator COR_ClosePlay(float delay){
        yield return new WaitForSeconds(delay);
        // lay_play.transform.DOScale(new Vector3(0.2f,0.2f,1),1f);
        StartCoroutine(FadeOut(pl_start,0));
        StartCoroutine(FadePlay(pl_heart0));
        StartCoroutine(FadePlay(pl_heart1));
        StartCoroutine(FadePlay(pl_heart2));
        StartCoroutine(FadePlay(pl_difficulty));
        StartCoroutine(FadePlay(pl_Left));
        StartCoroutine(FadePlay(pl_Right));
        yield return new WaitForSeconds(0.4f);
        lay_play.SetActive(false);
        yield break;
    }
    IEnumerator COR_CloseRule(float delay){
        yield return new WaitForSeconds(delay);
        // lay_rule.transform.DOScale(new Vector3(0.2f,0.2f,1),1f);
        StartCoroutine(FadeOut(ru_panel,0));
        yield return new WaitForSeconds(0.4f);
        lay_rule.SetActive(false);
        yield break;
    }

    IEnumerator COR_CloseAward(float delay){
        yield return new WaitForSeconds(delay);
        // lay_award.transform.DOScale(new Vector3(0.2f,0.2f,1),1f);
        yield return new WaitForSeconds(1f);
        lay_award.SetActive(false);
        yield break;
    }

    IEnumerator COR_CloseConfig(float delay){
        yield return new WaitForSeconds(delay);
        // lay_config.transform.DOScale(new Vector3(0.2f,0.2f,1),1f);
        yield return new WaitForSeconds(1f);
        lay_config.SetActive(false);
        yield break;
    }

    IEnumerator Fadein(GameObject gameObject, float delay){
        gameObject.SetActive(false);
        yield return new WaitForSeconds(delay);
        gameObject.SetActive(true);
        // Image image = gameObject.GetComponent<Image>();
        Outline outline = gameObject.GetComponent<Outline>();
        Color col = outline.effectColor;
        outline.effectColor = new Color(col.r, col.g, col.b, 0f);
        // outline.DOFade(0f, 0.01f);
        outline.DOFade(0.6f, 0.4f);
        yield return new WaitForSeconds(0.4f);
        yield break;
    }
    IEnumerator FadeOut(GameObject gameObject, float delay){
        yield return new WaitForSeconds(delay);
        // gameObject.SetActive(true);
        Image image = gameObject.GetComponent<Image>();
        Outline outline = gameObject.GetComponent<Outline>();
        TextMeshProUGUI txt = gameObject.GetComponentInChildren<TextMeshProUGUI>();
        // Color col = outline.effectColor;
        // outline.effectColor = new Color(col.r, col.g, col.b, 0f);
        image.DOFade(0f, 0.4f);
        outline.DOFade(0f, 0.4f);
        txt.DOFade(0f, 0.4f);
        yield return new WaitForSeconds(0.4f);
        gameObject.SetActive(false);
        yield break;
    }
    IEnumerator FadePlay(GameObject gameObject){
        Image image = gameObject.GetComponent<Image>();
        Color color = image.color;
        image.DOFade(0f, 0.4f);
        yield return new WaitForSeconds(0.4f);
        image.color = color;
        yield break;
    }

    // IEnumerator FadeinConfig(){
        // go_Config.SetActive(true);
        // go_Config.transform.position = new Vector3(1000, 550, 0);
        // yield return new WaitForSeconds(0.1f);
        // go_Config.transform.DOLocalMove(new Vector3(900, 480,0), 2f);
    // }

    IEnumerator LoadNextSceneAsync(){
        ddol.difficulty = difficulty;
        AsyncOperation asyncLoad = SceneManager.LoadSceneAsync("Sce_battle");
        asyncLoad.allowSceneActivation = false;
        yield return StartCoroutine(COR_Wall());
        asyncLoad.allowSceneActivation = true;
        while (!asyncLoad.isDone){
            yield return null;
        }
    }

    IEnumerator COR_Wall(){
        wall.transform.DOLocalMove(new Vector3(0,0,0), 1f);
        yield return new WaitForSeconds(1f);
        yield return new WaitForSeconds(0.4f);
        yield break;
    }

    void ChangeDif(){
        var text = pl_difficulty.GetComponentInChildren<TextMeshProUGUI>();
        var text_sub = pl_txt.GetComponentInChildren<TextMeshProUGUI>();
        switch(difficulty){
            case 0:
                text.text = "れべる 1";
                text_sub.text = "純粋無垢少年";
                pl_heart0.GetComponent<Image>().color = new Color(222/252f,0,0);
                pl_heart1.GetComponent<Image>().color = new Color(222/252f,0,0);
                pl_heart2.GetComponent<Image>().color = new Color(222/252f,0,0);
                wall_heart0.GetComponent<Image>().color = new Color(222/252f,0,0);
                wall_heart1.GetComponent<Image>().color = new Color(222/252f,0,0);
                wall_heart2.GetComponent<Image>().color = new Color(222/252f,0,0);
            break;
            case 1:
                text.text = "れべる 2";
                text_sub.text = "むっつり少年";
                pl_heart0.GetComponent<Image>().color = new Color(222/252f,0,0);
                pl_heart1.GetComponent<Image>().color = new Color(222/252f,0,0);
                pl_heart2.GetComponent<Image>().color = new Color(0,0,0);
                wall_heart0.GetComponent<Image>().color = new Color(222/252f,0,0);
                wall_heart1.GetComponent<Image>().color = new Color(222/252f,0,0);
                wall_heart2.GetComponent<Image>().color = new Color(0,0,0);
            break;
            case 2:
                text.text = "れべる 3";
                text_sub.text = "ドスケベ少年";
                pl_heart0.GetComponent<Image>().color = new Color(222/252f,0,0);
                pl_heart1.GetComponent<Image>().color = new Color(0,0,0);
                pl_heart2.GetComponent<Image>().color = new Color(0,0,0);
                wall_heart0.GetComponent<Image>().color = new Color(222/252f,0,0);
                wall_heart1.GetComponent<Image>().color = new Color(0,0,0);
                wall_heart2.GetComponent<Image>().color = new Color(0,0,0);
            break;
        }
    }
}
