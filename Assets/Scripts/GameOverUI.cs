using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// GameOver画面UIの制御
/// </summary>
public class GameOverUI:MonoBehaviour{
    //ゲームオーバ時に出すスコアのテキストボックス
    [SerializeField]TextMeshProUGUI _gameOverScoreText;
    [SerializeField]Button _continueButton; //コンティニューボタン
    [SerializeField]Button _quitButton;     //終了ボタン
    
    GameObject _gameOverPanel;//ゲームオーバパネル
        
    void Awake(){
        _gameOverPanel=gameObject;
    }

    void Start(){
        //UIをGameManagerに渡す
        GameManager.ins.gameOverPanel=_gameOverPanel;
        GameManager.ins.gameOverScoreText=_gameOverScoreText;
        GameManager.ins.continueButton=_continueButton;
        GameManager.ins.quitButton=_quitButton;
        
        _gameOverPanel.SetActive(false);//初期状態では非表示
    }
}