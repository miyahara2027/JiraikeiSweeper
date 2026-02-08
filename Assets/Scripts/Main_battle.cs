using System.Collections;
using System.Linq;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;
using Unity.Collections;
using TMPro;
using UnityEngine.SceneManagement;
using UnityEngine.TextCore.Text;

public class Main_battle : MonoBehaviour
{
    [SerializeField]private DDOL ddol;
    public GameObject go_10x10;
    public GameObject go_24x16;
    public GameObject go_32x20;
    public Image[] unit_10x10;
    public Block[] block_10x10;
    public Image[] unit_24x16;
    public Block[] block_24x16;
    public Image[] unit_32x20;
    public Block[] block_32x20;
    public Sprite[] oji;
    public Sprite[] flag;
    public GameObject wall;
    public TextMeshProUGUI wall_round;
    public GameObject wall_heart0;
    public GameObject wall_heart1;
    public GameObject wall_heart2;
    public TextMeshProUGUI info_round;
    public Image info_heart1;
    public Image info_heart2;
    public Image info_heart3;
    public GameObject result;
    public GameObject obi;
    public Button nextRetryButton;
    public Button titleButton;
    public TMP_FontAsset hangyaku;
    public GameObject info_jk;
    public GameObject info_pink;
    public GameObject info_purple;
    public GameObject info_black;
    public GameObject info_ol;
    public GameObject info_idle;
    public GameObject info_idleunit;
    public GameObject info_flag_pin;
    public GameObject info_flag_pur;
    public GameObject info_flag_bla;

    private int[] arr_10x10 = new int[10*10];
    private int[] arr_24x16 = new int[24*16];
    private int[] arr_32x20 = new int[32*20];
    private int[] isOpen_10x10 = Enumerable.Repeat(0, 10*10).ToArray();
    private int[] isOpen_24x16 = Enumerable.Repeat(0, 24*16).ToArray();
    private int[] isOpen_32x20 = Enumerable.Repeat(0, 32*20).ToArray();
    private int[] ran_10x10 = Enumerable.Range(0, 10*10).ToArray();
    private int[] ran_24x16 = Enumerable.Range(0, 24*16).ToArray();
    private int[] ran_32x20 = Enumerable.Range(0, 32*20).ToArray();
    private bool isActive = false;

    private int[] arr_unit = {0,0,0,0,0,0,0};
    // private int[] arr_10x10 = new int[10*10];

    private int difficulty;
    private int hp;
    private bool isClear = false;

    private int next = 1;

    private enum State{
        r01,
        r02,
        r03,
        r04,
        r05,
        r06,
        r07,
        r08,
        r09,
        r10,
        result,
    }
    [SerializeField]private State currentstate = State.r01;

    private Color col_pin;
    private Color col_pin_dark;
    private Color col_blue;

    // Start is called before the first frame update
    void Start()
    {
        ColorUtility.TryParseHtmlString("#fc9db8", out col_pin);
        ColorUtility.TryParseHtmlString("#9db8fc", out col_blue);
        ColorUtility.TryParseHtmlString("#4d2f38", out col_pin_dark);
        isActive = false;
        wall.transform.position = new Vector3(0,0,0);
        ddol = GameObject.Find("DDOL").GetComponent<DDOL>();
        difficulty = ddol.difficulty;
        isClear = false;
        ResetHP();
        arr_10x10 = Enumerable.Repeat(0, 10*10).ToArray();
        arr_24x16 = Enumerable.Repeat(0, 24*16).ToArray();
        arr_32x20 = Enumerable.Repeat(0, 32*20).ToArray();
        
        switch(currentstate){
            case State.r01:
                next = 1;
                StartCoroutine(COR_ReadR01(0));
            break;
            case State.r02:
                next = 2;
                StartCoroutine(COR_ReadR02(0));
            break;
            case State.r03:
                next = 3;
                StartCoroutine(COR_ReadR03(0));
            break;
            case State.r04:
                next = 4;
                StartCoroutine(COR_ReadR04(0));
            break;
            case State.r05:
                next = 5;
                StartCoroutine(COR_ReadR05(0));
            break;
            case State.r06:
                next = 6;
                StartCoroutine(COR_ReadR06(0));
            break;
            case State.r07:
                next = 7;
                StartCoroutine(COR_ReadR07(0));
            break;
            case State.r08:
                next = 8;
                StartCoroutine(COR_ReadR08(0));
            break;
            case State.r09:
                next = 9;
                StartCoroutine(COR_ReadR09(0));
            break;
            case State.r10:
                next = 10;
                StartCoroutine(COR_ReadR10(0));
            break;
            case State.result:
                StartCoroutine(COR_ReadResult(0));
            break;
        }
        StartCoroutine(COR_Wall_open(0));
    }

    // Update is called once per frame
    void Update()
    {
        switch(currentstate){
            case State.r01:
                OutBattle(10*10);
            break;
            case State.r02:
                OutBattle(10*10);
            break;
            case State.r03:
                OutBattle(10*10);
            break;
            case State.r04:
                OutBattle(10*10);
            break;
            case State.r05:
                OutBattle(10*10);
            break;
            case State.r06:
                OutBattle(10*10);
            break;
            case State.r07:
                OutBattle(24*16);
            break;
            case State.r08:
                OutBattle(24*16);
            break;
            case State.r09:
                OutBattle(24*16);
            break;
            case State.r10:
                OutBattle(32*20);
            break;
            case State.result:
                OutResult();
            break;
        }
    }

    void OutResult(){
        if(titleButton.isClicked){
            wall_round.text = "地雷系スイーパー";
            wall_round.color = col_pin_dark;
            wall_round.font = hangyaku;
            StartCoroutine(LoadNextSceneAsync());
        }
        if(next < 11 && nextRetryButton.isClicked){
            isClear = false;
            hp = 3;
            switch(next){
                case 1:
                    wall_round.text = "Round 1";
                    info_round.text = "Round\n1";
                    StartCoroutine(COR_Wall_close());
                    StartCoroutine(COR_ReadR01(1.4f));
                    StartCoroutine(COR_Wall_open(1.4f));
                break;
                case 2:
                    wall_round.text = "Round 2";
                    info_round.text = "Round\n2";
                    StartCoroutine(COR_Wall_close());
                    StartCoroutine(COR_ReadR02(1.4f));
                    StartCoroutine(COR_Wall_open(1.4f));
                break;
                case 3:
                    wall_round.text = "Round 3";
                    info_round.text = "Round\n3";
                    StartCoroutine(COR_Wall_close());
                    StartCoroutine(COR_ReadR03(1.4f));
                    StartCoroutine(COR_Wall_open(1.4f));
                break;
                case 4:
                    wall_round.text = "Round 4";
                    info_round.text = "Round\n4";
                    StartCoroutine(COR_Wall_close());
                    StartCoroutine(COR_ReadR04(1.4f));
                    StartCoroutine(COR_Wall_open(1.4f));
                break;
                case 5:
                    wall_round.text = "Round 5";
                    info_round.text = "Round\n5";
                    StartCoroutine(COR_Wall_close());
                    StartCoroutine(COR_ReadR05(1.4f));
                    StartCoroutine(COR_Wall_open(1.4f));
                break;
                case 6:
                    wall_round.text = "Round 6";
                    info_round.text = "Round\n6";
                    StartCoroutine(COR_Wall_close());
                    StartCoroutine(COR_ReadR06(1.4f));
                    StartCoroutine(COR_Wall_open(1.4f));
                break;
                case 7:
                    wall_round.text = "Round 7";
                    info_round.text = "Round\n7";
                    StartCoroutine(COR_Wall_close());
                    StartCoroutine(COR_ReadR07(1.4f));
                    StartCoroutine(COR_Wall_open(1.4f));
                break;
                case 8:
                    wall_round.text = "Round 8";
                    info_round.text = "Round\n8";
                    StartCoroutine(COR_Wall_close());
                    StartCoroutine(COR_ReadR08(1.4f));
                    StartCoroutine(COR_Wall_open(1.4f));
                break;
                case 9:
                    wall_round.text = "Round 9";
                    info_round.text = "Round\n9";
                    StartCoroutine(COR_Wall_close());
                    StartCoroutine(COR_ReadR09(1.4f));
                    StartCoroutine(COR_Wall_open(1.4f));
                break;
                case 10:
                    wall_round.text = "Round 10";
                    info_round.text = "Round\n10";
                    StartCoroutine(COR_Wall_close());
                    StartCoroutine(COR_ReadR10(1.4f));
                    StartCoroutine(COR_Wall_open(1.4f));
                break;
            }
        }
    }

    void OutBattle(int len){
        CheckClick(len);
        if(hp <= 0){
            StartCoroutine(COR_ReadResult(0));
        }
        if(isClear){
            StartCoroutine(COR_ReadResult(0));
        }
    }

    // void BlockFlag(int i){
    //     switch(currentstate){
    //         case State.r01:
    //             if(block_10x10[i].isFlag){
    //                 isOpen_10x10[i] = 1 - isOpen_10x10[i];
    //                 block_10x10[i].GetComponent<Image>().sprite = flag[isOpen_10x10[i]-1];
    //             }
    //         break;
    //     }
    // }

    void CheckClick(int len){
        bool checkClear = true;
        int flag_pin = 0;
        int flag_pur = 0;
        int flag_bla = 0;
        for(int i=0; i<len; i++){
            switch(len){
                case 10*10:
                    if(isOpen_10x10[i] != -1){
                        if(block_10x10[i].isClicked){
                            OpenBlock(len, i);
                        }
                        switch(block_10x10[i].flag){
                            case 0:
                            break;
                            case 1:
                                flag_pin++;
                            break;
                            case 2:
                                flag_pur++;
                            break;
                            case 3:
                                flag_bla++;
                            break;
                        }
                        if(checkClear){
                            if(arr_10x10[i] < -1 && arr_10x10[i] > -5){
                            
                            }else{
                                checkClear = false;
                            }
                        }
                    }
                break;
                case 24*16:
                    if(isOpen_24x16[i] != -1){
                        if(block_24x16[i].isClicked){
                            OpenBlock(len, i);
                        }
                        switch(block_24x16[i].flag){
                            case 0:
                            break;
                            case 1:
                                flag_pin++;
                            break;
                            case 2:
                                flag_pur++;
                            break;
                            case 3:
                                flag_bla++;
                            break;
                        }
                        if(checkClear){
                            if(arr_24x16[i] < -1 && arr_24x16[i] > -5){
                            
                            }else{
                                checkClear = false;
                            }
                        }
                    }
                break;
                case 32*20:
                    if(isOpen_32x20[i] != -1){
                        if(block_32x20[i].isClicked){
                            OpenBlock(len, i);
                        }
                        switch(block_32x20[i].flag){
                            case 0:
                            break;
                            case 1:
                                flag_pin++;
                            break;
                            case 2:
                                flag_pur++;
                            break;
                            case 3:
                                flag_bla++;
                            break;
                        }
                        if(checkClear){
                            if(arr_32x20[i] < -1 && arr_32x20[i] > -5){
                            
                            }else{
                                checkClear = false;
                            }
                        }
                    }
                break;
            }
        }
        info_flag_pin.GetComponentInChildren<TextMeshProUGUI>().text = "x " + flag_pin.ToString();
        info_flag_pur.GetComponentInChildren<TextMeshProUGUI>().text = "x " + flag_pur.ToString();
        info_flag_bla.GetComponentInChildren<TextMeshProUGUI>().text = "x " + flag_bla.ToString();

        if(checkClear)ClearRound();
    }

    void OpenBlock(int len, int n){
        switch(len){
            case 10*10:
                isOpen_10x10[n] = -1;
            break;
            case 24*16:
                isOpen_24x16[n] = -1;
            break;
            case 32*20:
                isOpen_32x20[n] = -1;
            break;
        }
        Image image = block_10x10[0].gameObject.GetComponent<Image>();
        switch(len){
            case 10*10:
                image = block_10x10[n].gameObject.GetComponent<Image>();
                if(arr_10x10[n] == 0){
                    int x = 10;
                    int[] filter_3x3 = {
                        -1*x-1, -1*x, -1*x+1,
                        -1, 0, 1,
                        x-1, x, x+1
                    };
                    for(int j=0; j<9; j++){
                        if(j==4)continue;
                        if(n+filter_3x3[j] < 0 || n+filter_3x3[j] > len-1)continue;
                        if((int)n/x == (int)(n+filter_3x3[j])/x +1-(int)j/3){
                            if(isOpen_10x10[n+filter_3x3[j]] != -1){
                                OpenBlock(10*10, n+filter_3x3[j]);
                            }
                        }
                    }
                }else if(arr_10x10[n] == -1){
                    // ClearRound();
                }else if(arr_10x10[n] < -1 && arr_10x10[n] > -5){
                    Damage();
                }
            break;
            case 24*16:
                image = block_24x16[n].gameObject.GetComponent<Image>();
                if(arr_24x16[n] == 0){
                    int x = 24;
                    int[] filter_3x3 = {
                        -1*x-1, -1*x, -1*x+1,
                        -1, 0, 1,
                        x-1, x, x+1
                    };
                    for(int j=0; j<9; j++){
                        if(j==4)continue;
                        if(n+filter_3x3[j] < 0 || n+filter_3x3[j] > len-1)continue;
                        if((int)n/x == (int)(n+filter_3x3[j])/x +1-(int)j/3){
                            if(isOpen_24x16[n+filter_3x3[j]] != -1){
                                OpenBlock(24*16, n+filter_3x3[j]);
                            }
                        }
                    }
                }else if(arr_24x16[n] == -1){
                    // ClearRound();
                }else if(arr_24x16[n] < -1 && arr_24x16[n] > -5){
                    Damage();
                }
            break;
            case 32*20:
                image = block_32x20[n].gameObject.GetComponent<Image>();
                if(arr_32x20[n] == 0){
                    int x = 32;
                    int[] filter_3x3 = {
                        -1*x-1, -1*x, -1*x+1,
                        -1, 0, 1,
                        x-1, x, x+1
                    };
                    for(int j=0; j<9; j++){
                        if(j==4)continue;
                        if(n+filter_3x3[j] < 0 || n+filter_3x3[j] > len-1)continue;
                        if((int)n/x == (int)(n+filter_3x3[j])/x +1-(int)j/3){
                            if(isOpen_32x20[n+filter_3x3[j]] != -1){
                                OpenBlock(32*20, n+filter_3x3[j]);
                            }
                        }
                    }
                }else if(arr_32x20[n] == -1){
                    // ClearRound();
                }else if(arr_32x20[n] < -1 && arr_32x20[n] > -5){
                    Damage();
                }
            break;
        }
        image.DOFade(0,0.3f);
    }

    void ClearRound(){
        isClear = true;
        next++;
    }

    void Damage(){
        hp--;
        switch(hp){
            case 3:
                info_heart1.color = new Color(222/252f,0,0);
                info_heart2.color = new Color(222/252f,0,0);
                info_heart3.color = new Color(222/252f,0,0);
            break;
            case 2:
                info_heart1.color = new Color(222/252f,0,0);
                info_heart2.color = new Color(222/252f,0,0);
                info_heart3.color = new Color(0,0,0);
            break;
            case 1:
                info_heart1.color = new Color(222/252f,0,0);
                info_heart2.color = new Color(0,0,0);
                info_heart3.color = new Color(0,0,0);
            break;
            case 0:
                info_heart1.color = new Color(0,0,0);
                info_heart2.color = new Color(0,0,0);
                info_heart3.color = new Color(0,0,0);
            break;
        }
    }

    IEnumerator COR_ReadR01(float delay){
        yield return new WaitForSeconds(delay);
        go_10x10.SetActive(true);
        go_24x16.SetActive(false);
        go_32x20.SetActive(false);
        for(int i=0; i<10*10; i++){
            Image image = block_10x10[i].gameObject.GetComponent<Image>();
            image.color = col_blue;
        }
        arr_10x10 = Enumerable.Repeat(0, 10*10).ToArray();
        isOpen_10x10 = Enumerable.Repeat(0, 10*10).ToArray();
        arr_unit[0] = 1;
        arr_unit[1] = 7;
        arr_unit[2] = 0;
        arr_unit[3] = 0;
        arr_unit[4] = 0;
        arr_unit[5] = 0;
        arr_unit[6] = 0;
        info_jk.GetComponentInChildren<TextMeshProUGUI>().text = "x " + arr_unit[0].ToString();
        info_pink.GetComponentInChildren<TextMeshProUGUI>().text = "x " + arr_unit[1].ToString();
        info_purple.GetComponentInChildren<TextMeshProUGUI>().text = "x " + arr_unit[2].ToString();
        info_black.GetComponentInChildren<TextMeshProUGUI>().text = "x " + arr_unit[3].ToString();
        info_ol.GetComponentInChildren<TextMeshProUGUI>().text = "x " + arr_unit[4].ToString();
        info_idle.GetComponentInChildren<TextMeshProUGUI>().text = "x " + arr_unit[5].ToString();
        info_idleunit.GetComponentInChildren<TextMeshProUGUI>().text = "x " + arr_unit[6].ToString();
        Shuffle(ran_10x10);
        int count = 0;
        for(int i=0; i<arr_unit.Length; i++){
            for(int j=0; j<arr_unit[i]; j++){
                arr_10x10[ran_10x10[count]] = -(i+1);
                count++;
            }
        }
        FillUnit(arr_10x10);
        SetUnit(arr_10x10, unit_10x10);
        currentstate = State.r01;
        // for(int i=0; i<10*10; i++){
        //     // StartCoroutine(COR_ReadBlock(block_10x10[i], unit_10x10[i]));
        // }
        yield break;
    }
    IEnumerator COR_ReadR02(float delay){
        yield return new WaitForSeconds(delay);
        go_10x10.SetActive(true);
        go_24x16.SetActive(false);
        go_32x20.SetActive(false);
        for(int i=0; i<10*10; i++){
            Image image = block_10x10[i].gameObject.GetComponent<Image>();
            image.color = col_blue;
        }
        arr_10x10 = Enumerable.Repeat(0, 10*10).ToArray();
        isOpen_10x10 = Enumerable.Repeat(0, 10*10).ToArray();
        arr_unit[0] = 1;
        arr_unit[1] = 5;
        arr_unit[2] = 3;
        arr_unit[3] = 0;
        arr_unit[4] = 0;
        arr_unit[5] = 0;
        arr_unit[6] = 0;
        info_jk.GetComponentInChildren<TextMeshProUGUI>().text = "x " + arr_unit[0].ToString();
        info_pink.GetComponentInChildren<TextMeshProUGUI>().text = "x " + arr_unit[1].ToString();
        info_purple.GetComponentInChildren<TextMeshProUGUI>().text = "x " + arr_unit[2].ToString();
        info_black.GetComponentInChildren<TextMeshProUGUI>().text = "x " + arr_unit[3].ToString();
        info_ol.GetComponentInChildren<TextMeshProUGUI>().text = "x " + arr_unit[4].ToString();
        info_idle.GetComponentInChildren<TextMeshProUGUI>().text = "x " + arr_unit[5].ToString();
        info_idleunit.GetComponentInChildren<TextMeshProUGUI>().text = "x " + arr_unit[6].ToString();
        Shuffle(ran_10x10);
        int count = 0;
        for(int i=0; i<arr_unit.Length; i++){
            for(int j=0; j<arr_unit[i]; j++){
                arr_10x10[ran_10x10[count]] = -(i+1);
                count++;
            }
        }
        FillUnit(arr_10x10);
        SetUnit(arr_10x10, unit_10x10);
        currentstate = State.r02;
        yield break;
    }
    IEnumerator COR_ReadR03(float delay){
        yield return new WaitForSeconds(delay);
        go_10x10.SetActive(true);
        go_24x16.SetActive(false);
        go_32x20.SetActive(false);
        for(int i=0; i<10*10; i++){
            Image image = block_10x10[i].gameObject.GetComponent<Image>();
            image.color = col_blue;
        }
        arr_10x10 = Enumerable.Repeat(0, 10*10).ToArray();
        isOpen_10x10 = Enumerable.Repeat(0, 10*10).ToArray();
        arr_unit[0] = 1;
        arr_unit[1] = 5;
        arr_unit[2] = 0;
        arr_unit[3] = 3;
        arr_unit[4] = 0;
        arr_unit[5] = 0;
        arr_unit[6] = 0;
        info_jk.GetComponentInChildren<TextMeshProUGUI>().text = "x " + arr_unit[0].ToString();
        info_pink.GetComponentInChildren<TextMeshProUGUI>().text = "x " + arr_unit[1].ToString();
        info_purple.GetComponentInChildren<TextMeshProUGUI>().text = "x " + arr_unit[2].ToString();
        info_black.GetComponentInChildren<TextMeshProUGUI>().text = "x " + arr_unit[3].ToString();
        info_ol.GetComponentInChildren<TextMeshProUGUI>().text = "x " + arr_unit[4].ToString();
        info_idle.GetComponentInChildren<TextMeshProUGUI>().text = "x " + arr_unit[5].ToString();
        info_idleunit.GetComponentInChildren<TextMeshProUGUI>().text = "x " + arr_unit[6].ToString();
        Shuffle(ran_10x10);
        int count = 0;
        for(int i=0; i<arr_unit.Length; i++){
            for(int j=0; j<arr_unit[i]; j++){
                arr_10x10[ran_10x10[count]] = -(i+1);
                count++;
            }
        }
        FillUnit(arr_10x10);
        SetUnit(arr_10x10, unit_10x10);
        currentstate = State.r03;
        yield break;
    }
    IEnumerator COR_ReadR04(float delay){
        yield return new WaitForSeconds(delay);
        go_10x10.SetActive(true);
        go_24x16.SetActive(false);
        go_32x20.SetActive(false);
        for(int i=0; i<10*10; i++){
            Image image = block_10x10[i].gameObject.GetComponent<Image>();
            image.color = col_blue;
        }
        arr_10x10 = Enumerable.Repeat(0, 10*10).ToArray();
        isOpen_10x10 = Enumerable.Repeat(0, 10*10).ToArray();
        arr_unit[0] = 1;
        arr_unit[1] = 7;
        arr_unit[2] = 0;
        arr_unit[3] = 0;
        arr_unit[4] = 15;
        arr_unit[5] = 0;
        arr_unit[6] = 0;
        info_jk.GetComponentInChildren<TextMeshProUGUI>().text = "x " + arr_unit[0].ToString();
        info_pink.GetComponentInChildren<TextMeshProUGUI>().text = "x " + arr_unit[1].ToString();
        info_purple.GetComponentInChildren<TextMeshProUGUI>().text = "x " + arr_unit[2].ToString();
        info_black.GetComponentInChildren<TextMeshProUGUI>().text = "x " + arr_unit[3].ToString();
        info_ol.GetComponentInChildren<TextMeshProUGUI>().text = "x " + arr_unit[4].ToString();
        info_idle.GetComponentInChildren<TextMeshProUGUI>().text = "x " + arr_unit[5].ToString();
        info_idleunit.GetComponentInChildren<TextMeshProUGUI>().text = "x " + arr_unit[6].ToString();
        Shuffle(ran_10x10);
        int count = 0;
        for(int i=0; i<arr_unit.Length; i++){
            for(int j=0; j<arr_unit[i]; j++){
                arr_10x10[ran_10x10[count]] = -(i+1);
                count++;
            }
        }
        FillUnit(arr_10x10);
        SetUnit(arr_10x10, unit_10x10);
        currentstate = State.r04;
        yield break;
    }
    IEnumerator COR_ReadR05(float delay){
        yield return new WaitForSeconds(delay);
        go_10x10.SetActive(true);
        go_24x16.SetActive(false);
        go_32x20.SetActive(false);
        for(int i=0; i<10*10; i++){
            Image image = block_10x10[i].gameObject.GetComponent<Image>();
            image.color = col_blue;
        }
        arr_10x10 = Enumerable.Repeat(0, 10*10).ToArray();
        isOpen_10x10 = Enumerable.Repeat(0, 10*10).ToArray();
        arr_unit[0] = 1;
        arr_unit[1] = 7;
        arr_unit[2] = 0;
        arr_unit[3] = 0;
        arr_unit[4] = 0;
        arr_unit[5] = 4;
        arr_unit[6] = 0;
        info_jk.GetComponentInChildren<TextMeshProUGUI>().text = "x " + arr_unit[0].ToString();
        info_pink.GetComponentInChildren<TextMeshProUGUI>().text = "x " + arr_unit[1].ToString();
        info_purple.GetComponentInChildren<TextMeshProUGUI>().text = "x " + arr_unit[2].ToString();
        info_black.GetComponentInChildren<TextMeshProUGUI>().text = "x " + arr_unit[3].ToString();
        info_ol.GetComponentInChildren<TextMeshProUGUI>().text = "x " + arr_unit[4].ToString();
        info_idle.GetComponentInChildren<TextMeshProUGUI>().text = "x " + arr_unit[5].ToString();
        info_idleunit.GetComponentInChildren<TextMeshProUGUI>().text = "x " + arr_unit[6].ToString();
        Shuffle(ran_10x10);
        int count = 0;
        for(int i=0; i<arr_unit.Length; i++){
            for(int j=0; j<arr_unit[i]; j++){
                arr_10x10[ran_10x10[count]] = -(i+1);
                count++;
            }
        }
        FillUnit(arr_10x10);
        SetUnit(arr_10x10, unit_10x10);
        currentstate = State.r05;
        yield break;
    }
    IEnumerator COR_ReadR06(float delay){
        yield return new WaitForSeconds(delay);
        go_10x10.SetActive(true);
        go_24x16.SetActive(false);
        go_32x20.SetActive(false);
        for(int i=0; i<10*10; i++){
            Image image = block_10x10[i].gameObject.GetComponent<Image>();
            image.color = col_blue;
        }
        arr_10x10 = Enumerable.Repeat(0, 10*10).ToArray();
        isOpen_10x10 = Enumerable.Repeat(0, 10*10).ToArray();
        arr_unit[0] = 1;
        arr_unit[1] = 4;
        arr_unit[2] = 2;
        arr_unit[3] = 2;
        arr_unit[4] = 0;
        arr_unit[5] = 0;
        arr_unit[6] = 0;
        info_jk.GetComponentInChildren<TextMeshProUGUI>().text = "x " + arr_unit[0].ToString();
        info_pink.GetComponentInChildren<TextMeshProUGUI>().text = "x " + arr_unit[1].ToString();
        info_purple.GetComponentInChildren<TextMeshProUGUI>().text = "x " + arr_unit[2].ToString();
        info_black.GetComponentInChildren<TextMeshProUGUI>().text = "x " + arr_unit[3].ToString();
        info_ol.GetComponentInChildren<TextMeshProUGUI>().text = "x " + arr_unit[4].ToString();
        info_idle.GetComponentInChildren<TextMeshProUGUI>().text = "x " + arr_unit[5].ToString();
        info_idleunit.GetComponentInChildren<TextMeshProUGUI>().text = "x " + arr_unit[6].ToString();
        Shuffle(ran_10x10);
        int count = 0;
        for(int i=0; i<arr_unit.Length; i++){
            for(int j=0; j<arr_unit[i]; j++){
                arr_10x10[ran_10x10[count]] = -(i+1);
                count++;
            }
        }
        FillUnit(arr_10x10);
        SetUnit(arr_10x10, unit_10x10);
        currentstate = State.r06;
        yield break;
    }
    IEnumerator COR_ReadR07(float delay){
        yield return new WaitForSeconds(delay);
        go_10x10.SetActive(false);
        go_24x16.SetActive(true);
        go_32x20.SetActive(false);
        for(int i=0; i<24*16; i++){
            Image image = block_24x16[i].gameObject.GetComponent<Image>();
            image.color = col_blue;
        }
        arr_24x16 = Enumerable.Repeat(0, 24*16).ToArray();
        isOpen_24x16 = Enumerable.Repeat(0, 24*16).ToArray();
        arr_unit[0] = 1;
        arr_unit[1] = 7;
        arr_unit[2] = 3;
        arr_unit[3] = 3;
        arr_unit[4] = 0;
        arr_unit[5] = 0;
        arr_unit[6] = 0;
        info_jk.GetComponentInChildren<TextMeshProUGUI>().text = "x " + arr_unit[0].ToString();
        info_pink.GetComponentInChildren<TextMeshProUGUI>().text = "x " + arr_unit[1].ToString();
        info_purple.GetComponentInChildren<TextMeshProUGUI>().text = "x " + arr_unit[2].ToString();
        info_black.GetComponentInChildren<TextMeshProUGUI>().text = "x " + arr_unit[3].ToString();
        info_ol.GetComponentInChildren<TextMeshProUGUI>().text = "x " + arr_unit[4].ToString();
        info_idle.GetComponentInChildren<TextMeshProUGUI>().text = "x " + arr_unit[5].ToString();
        info_idleunit.GetComponentInChildren<TextMeshProUGUI>().text = "x " + arr_unit[6].ToString();
        Shuffle(ran_24x16);
        int count = 0;
        for(int i=0; i<arr_unit.Length; i++){
            for(int j=0; j<arr_unit[i]; j++){
                arr_24x16[ran_24x16[count]] = -(i+1);
                count++;
            }
        }
        FillUnit(arr_24x16);
        SetUnit(arr_24x16, unit_24x16);
        currentstate = State.r07;
        yield break;
    }
    IEnumerator COR_ReadR08(float delay){
        yield return new WaitForSeconds(delay);
        go_10x10.SetActive(false);
        go_24x16.SetActive(true);
        go_32x20.SetActive(false);
        for(int i=0; i<24*16; i++){
            Image image = block_24x16[i].gameObject.GetComponent<Image>();
            image.color = col_blue;
        }
        arr_24x16 = Enumerable.Repeat(0, 24*16).ToArray();
        isOpen_24x16 = Enumerable.Repeat(0, 24*16).ToArray();
        arr_unit[0] = 1;
        arr_unit[1] = 7;
        arr_unit[2] = 3;
        arr_unit[3] = 3;
        arr_unit[4] = 0;
        arr_unit[5] = 0;
        arr_unit[6] = 0;
        info_jk.GetComponentInChildren<TextMeshProUGUI>().text = "x " + arr_unit[0].ToString();
        info_pink.GetComponentInChildren<TextMeshProUGUI>().text = "x " + arr_unit[1].ToString();
        info_purple.GetComponentInChildren<TextMeshProUGUI>().text = "x " + arr_unit[2].ToString();
        info_black.GetComponentInChildren<TextMeshProUGUI>().text = "x " + arr_unit[3].ToString();
        info_ol.GetComponentInChildren<TextMeshProUGUI>().text = "x " + arr_unit[4].ToString();
        info_idle.GetComponentInChildren<TextMeshProUGUI>().text = "x " + arr_unit[5].ToString();
        info_idleunit.GetComponentInChildren<TextMeshProUGUI>().text = "x " + arr_unit[6].ToString();
        Shuffle(ran_24x16);
        int count = 0;
        for(int i=0; i<arr_unit.Length; i++){
            for(int j=0; j<arr_unit[i]; j++){
                arr_24x16[ran_24x16[count]] = -(i+1);
                count++;
            }
        }
        FillUnit(arr_24x16);
        SetUnit(arr_24x16, unit_24x16);
        currentstate = State.r08;
        yield break;
    }
    IEnumerator COR_ReadR09(float delay){
        yield return new WaitForSeconds(delay);
        go_10x10.SetActive(false);
        go_24x16.SetActive(true);
        go_32x20.SetActive(false);
        for(int i=0; i<24*16; i++){
            Image image = block_24x16[i].gameObject.GetComponent<Image>();
            image.color = col_blue;
        }
        arr_24x16 = Enumerable.Repeat(0, 24*16).ToArray();
        isOpen_24x16 = Enumerable.Repeat(0, 24*16).ToArray();
        arr_unit[0] = 1;
        arr_unit[1] = 7;
        arr_unit[2] = 3;
        arr_unit[3] = 3;
        arr_unit[4] = 0;
        arr_unit[5] = 0;
        arr_unit[6] = 0;
        info_jk.GetComponentInChildren<TextMeshProUGUI>().text = "x " + arr_unit[0].ToString();
        info_pink.GetComponentInChildren<TextMeshProUGUI>().text = "x " + arr_unit[1].ToString();
        info_purple.GetComponentInChildren<TextMeshProUGUI>().text = "x " + arr_unit[2].ToString();
        info_black.GetComponentInChildren<TextMeshProUGUI>().text = "x " + arr_unit[3].ToString();
        info_ol.GetComponentInChildren<TextMeshProUGUI>().text = "x " + arr_unit[4].ToString();
        info_idle.GetComponentInChildren<TextMeshProUGUI>().text = "x " + arr_unit[5].ToString();
        info_idleunit.GetComponentInChildren<TextMeshProUGUI>().text = "x " + arr_unit[6].ToString();
        Shuffle(ran_24x16);
        int count = 0;
        for(int i=0; i<arr_unit.Length; i++){
            for(int j=0; j<arr_unit[i]; j++){
                arr_24x16[ran_24x16[count]] = -(i+1);
                count++;
            }
        }
        FillUnit(arr_24x16);
        SetUnit(arr_24x16, unit_24x16);
        currentstate = State.r09;
        yield break;
    }
    IEnumerator COR_ReadR10(float delay){
        yield return new WaitForSeconds(delay);
        go_10x10.SetActive(false);
        go_24x16.SetActive(false);
        go_32x20.SetActive(true);
        for(int i=0; i<32*20; i++){
            Image image = block_32x20[i].gameObject.GetComponent<Image>();
            image.color = col_blue;
        }
        arr_32x20 = Enumerable.Repeat(0, 32*20).ToArray();
        isOpen_32x20 = Enumerable.Repeat(0, 32*20).ToArray();
        arr_unit[0] = 1;
        arr_unit[1] = 100;
        arr_unit[2] = 25;
        arr_unit[3] = 25;
        arr_unit[4] = 80;
        arr_unit[5] = 25;
        arr_unit[6] = 10;
        info_jk.GetComponentInChildren<TextMeshProUGUI>().text = "x " + arr_unit[0].ToString();
        info_pink.GetComponentInChildren<TextMeshProUGUI>().text = "x " + arr_unit[1].ToString();
        info_purple.GetComponentInChildren<TextMeshProUGUI>().text = "x " + arr_unit[2].ToString();
        info_black.GetComponentInChildren<TextMeshProUGUI>().text = "x " + arr_unit[3].ToString();
        info_ol.GetComponentInChildren<TextMeshProUGUI>().text = "x " + arr_unit[4].ToString();
        info_idle.GetComponentInChildren<TextMeshProUGUI>().text = "x " + arr_unit[5].ToString();
        info_idleunit.GetComponentInChildren<TextMeshProUGUI>().text = "x " + arr_unit[6].ToString();
        Shuffle(ran_32x20);
        int count = 0;
        for(int i=0; i<arr_unit.Length; i++){
            for(int j=0; j<arr_unit[i]; j++){
                arr_32x20[ran_32x20[count]] = -(i+1);
                count++;
            }
        }
        FillUnit(arr_32x20);
        SetUnit(arr_32x20, unit_32x20);
        currentstate = State.r10;
        yield break;
    }
    IEnumerator COR_ReadResult(float delay){
        currentstate = State.result;
        yield return new WaitForSeconds(delay);
        yield return new WaitForSeconds(0.3f);
        result.SetActive(true);
        // RectTransform rt = result.GetComponent<RectTransform>();
        // rt.sizeDelta = new Vector2(0,220);
        // rt.DOSizeDelta(new Vector2(1920,20), 0.4f);
        obi.transform.DOLocalMoveX(0,0.4f);
        StartCoroutine(Fadein(nextRetryButton.gameObject, 0.4f));
        StartCoroutine(Fadein(titleButton.gameObject, 0.4f));
        if(isClear){
            nextRetryButton.gameObject.GetComponentInChildren<TextMeshProUGUI>().text = "ねくすと";
            obi.GetComponentInChildren<TextMeshProUGUI>().text = "Good JOb";
        }else{
            nextRetryButton.gameObject.GetComponentInChildren<TextMeshProUGUI>().text = "りとらい";
            obi.GetComponentInChildren<TextMeshProUGUI>().text = "Game Over";
        }
        if(next > 10){
            obi.GetComponentInChildren<TextMeshProUGUI>().text = "Game Clear";
            nextRetryButton.gameObject.SetActive(false);
        }
        yield break;
    }

    IEnumerator Fadein(GameObject gameObject, float delay){
        gameObject.SetActive(false);
        yield return new WaitForSeconds(delay);
        gameObject.SetActive(true);
        Image image = gameObject.GetComponent<Image>();
        Color col = image.color;
        image.color = new Color(col.r, col.g, col.b, 0f);
        // outline.DOFade(0f, 0.01f);
        image.DOFade(1f, 0.4f);
        yield return new WaitForSeconds(0.4f);
        yield break;
    }

    // IEnumerator COR_ReadBlock(GameObject block, Image unit){
    //     unit.gameObject.SetActive(false);
    //     block.SetActive(false);
    //     // Outline outline = block.GetComponent<Outline>();
    //     // outline.enabled = false;
    //     // block.transform.localScale = new Vector3(0.01f, 0.01f, 0.01f);
    //     // block.transform.DOScale(new Vector3(1,1,1), 1f);
    //     yield return new WaitForSeconds(0.5f);
    //     block.SetActive(true);
    //     // outline.enabled = true;
    //     unit.gameObject.SetActive(true);
    //     yield break;
    // }

    void FillUnit(int[] arr_xxx){
        int x = 10;
        int y = 10;
        switch(arr_xxx.Length){
            case 10*10:
                x = 10;
                y = 10;
            break;
            case 24*16:
                x = 24;
                y = 16;
            break;
            case 32*20:
                x = 32;
                y = 20;
            break;
        }
        int len = x*y;
        int[] filter_3x3 = {-1*x-1, -1*x, -1*x+1,
                            -1, 0, 1,
                            x-1, x, x+1
        };
        int[] filter_5x5 = {-2*x-2, -2*x-1, -2*x, -2*x+1, -2*x+2,
                            -1*x-2, -1*x-1, -1*x, -1*x+1, -1*x+2,
                            -2, -1, 0, 1, 2,
                            x-2, x-1, x, x+1, x+2,
                            2*x-2, 2*x-1, 2*x, 2*x+1, 2*x+2
        };
        for(int i=0; i<len; i++){
            if(arr_xxx[i] == -6){
                for(int j=0; j<9; j++){
                    if(i+filter_3x3[j] < 0 || i+filter_3x3[j] > len-1)continue;
                    if((int)i/x == (int)(i+filter_3x3[j])/x +1-(int)j/3){
                        if(arr_xxx[i+filter_3x3[j]] >= 0){
                            arr_xxx[i+filter_3x3[j]] = -8;
                        }
                    }
                }
            }
            if(arr_xxx[i] == -7){
                for(int j=0; j<25; j++){
                    if(i+filter_5x5[j] < 0 || i+filter_5x5[j] > len-1)continue;
                    if((int)i/x == (int)(i+filter_5x5[j])/x +2-(int)j/5){
                        if(arr_xxx[i+filter_5x5[j]] >= 0){
                            arr_xxx[i+filter_5x5[j]] = -8;
                        }
                    }
                }
            }
        }
        for(int i=0; i<len; i++){
            if(arr_xxx[i] < 0)continue;
            for(int j=0; j<9; j++){
                if(i+filter_3x3[j] < 0 || i+filter_3x3[j] > len-1)continue;
                if((int)i/x == (int)(i+filter_3x3[j])/x +1-(int)j/3){
                    switch(arr_xxx[i+filter_3x3[j]]){
                        case -1:
                            arr_xxx[i] += 1;
                        break;
                        case -2:
                            arr_xxx[i] += 1;
                        break;
                        case -3:
                            arr_xxx[i] += 0;
                        break;
                        case -4:
                            arr_xxx[i] += 2;
                        break;
                    }
                }
            }
            for(int j=0; j<25; j++){
                if(i+filter_5x5[j] < 0 || i+filter_5x5[j] > len-1)continue;
                if((int)i/x == (int)(i+filter_5x5[j])/x +2-(int)j/5){
                    switch(arr_xxx[i+filter_5x5[j]]){
                        case -1:
                            arr_xxx[i] += 1;
                        break;
                        case -2:
                            arr_xxx[i] += 0;
                        break;
                        case -3:
                            arr_xxx[i] += 1;
                        break;
                        case -4:
                            arr_xxx[i] += 0;
                        break;
                    }
                }
            }
        }
    }

    void SetUnit(int[] arr_xxx, Image[] unit_xxx){
        Color col_pin, col_pur, col_bla;
        ColorUtility.TryParseHtmlString("#fc9db8", out col_pin);
        ColorUtility.TryParseHtmlString("#e19dfc", out col_pur);
        ColorUtility.TryParseHtmlString("#050d1b", out col_bla);

        for(int i=0; i<arr_xxx.Length; i++){
            unit_xxx[i].color = Color.white;
            unit_xxx[i].sprite = null;
            switch(arr_xxx[i]){
                case 0:
                    unit_xxx[i].color = Color.white;
                break;
                case -1:
                    unit_xxx[i].color = Color.red;
                break;
                case -2:
                    unit_xxx[i].color = col_pin;
                break;
                case -3:
                    unit_xxx[i].color = col_pur;
                break;
                case -4:
                    unit_xxx[i].color = col_bla;
                break;
                case -5:
                    unit_xxx[i].color = Color.green;
                break;
                case -6:
                    unit_xxx[i].color = Color.yellow;
                break;
                case -7:
                    unit_xxx[i].color = Color.cyan;
                break;
                case -8:
                    unit_xxx[i].color = Color.blue;
                break;
                case 1:
                    unit_xxx[i].sprite = oji[0];
                break;
                case 2:
                    unit_xxx[i].sprite = oji[1];
                break;
                case 3:
                    unit_xxx[i].sprite = oji[2];
                break;
                case 4:
                    unit_xxx[i].sprite = oji[3];
                break;
                case 5:
                    unit_xxx[i].sprite = oji[4];
                break;
                case 6:
                    unit_xxx[i].sprite = oji[5];
                break;
                case 7:
                    unit_xxx[i].sprite = oji[6];
                break;
                case 8:
                    unit_xxx[i].sprite = oji[7];
                break;
                case 9:
                    unit_xxx[i].sprite = oji[8];
                break;
                default:
                    unit_xxx[i].sprite = oji[9];
                break;
            }
        }
    }

    IEnumerator COR_Wall_open(float delay){
        yield return new WaitForSeconds(delay);
        wall.transform.DOLocalMove(new Vector3(2500,0,0), 1f);
        yield return new WaitForSeconds(1f);
        wall.SetActive(false);
        wall.transform.localPosition = new Vector3(-2500,0,0);
        yield break;
    }

    IEnumerator COR_Wall_close(){
        wall.SetActive(true);
        wall.transform.DOLocalMove(new Vector3(0,0,0), 1f);
        yield return new WaitForSeconds(1f);
        result.SetActive(false);
        obi.transform.localPosition = new Vector3(2500, 80,0);
        ResetHP();
        yield return new WaitForSeconds(0.4f);
        yield break;
    }

    void ResetHP(){
        switch(difficulty){
            case 0:
                hp = 3;
                wall_heart0.GetComponent<Image>().color = new Color(222/252f,0,0);
                wall_heart1.GetComponent<Image>().color = new Color(222/252f,0,0);
                wall_heart2.GetComponent<Image>().color = new Color(222/252f,0,0);
                info_heart1.color = new Color(222/252f,0,0);
                info_heart2.color = new Color(222/252f,0,0);
                info_heart3.color = new Color(222/252f,0,0);
            break;
            case 1:
                hp = 2;
                wall_heart0.GetComponent<Image>().color = new Color(222/252f,0,0);
                wall_heart1.GetComponent<Image>().color = new Color(222/252f,0,0);
                wall_heart2.GetComponent<Image>().color = new Color(0,0,0);
                info_heart1.color = new Color(222/252f,0,0);
                info_heart2.color = new Color(222/252f,0,0);
                info_heart3.color = new Color(0,0,0);
            break;
            case 2:
                hp = 1;
                wall_heart0.GetComponent<Image>().color = new Color(222/252f,0,0);
                wall_heart1.GetComponent<Image>().color = new Color(0,0,0);
                wall_heart2.GetComponent<Image>().color = new Color(0,0,0);
                info_heart1.color = new Color(222/252f,0,0);
                info_heart2.color = new Color(0,0,0);
                info_heart3.color = new Color(0,0,0);
            break;
        }
    }

    void Shuffle(int[] arr){
        for(int i=arr.Length-1; i>0; i--){
            int j = Random.Range(0, i+1);
            Swap(arr, i,j);
        }
    }
    void Swap(int[] arr, int i, int j){
        int temp = arr[i];
        arr[i] = arr[j];
        arr[j] = temp; 
    }

    IEnumerator LoadNextSceneAsync(){
        // ddol.difficulty = difficulty;
        AsyncOperation asyncLoad = SceneManager.LoadSceneAsync("Sce_title");
        asyncLoad.allowSceneActivation = false;
        yield return StartCoroutine(COR_Wall_close());
        asyncLoad.allowSceneActivation = true;
        while (!asyncLoad.isDone){
            yield return null;
        }
    }
}
