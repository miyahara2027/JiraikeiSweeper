using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DDOL : MonoBehaviour
{
    public static DDOL instance;
    public int difficulty;
    private void Awake()
    {
        if( instance == null){
            instance = this;
            DontDestroyOnLoad(gameObject);
        }else{
            Destroy(gameObject);
        }
    }

    // public void subroutine(){
    //     Debug.Log("サブルーチンコール");
    // }
}
