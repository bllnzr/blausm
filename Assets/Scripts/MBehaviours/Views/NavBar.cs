using Lean.Gui;
using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

public class NavBar : MonoBehaviour
{
    public static List<GameObject> NavBarStack = new List<GameObject>();

    [Header("Sprites")]
    [SerializeField]
    protected Sprite _CompletedJB;

    [SerializeField]
    protected Sprite _InCompletedJB;

    [Header("Bound Objects")]
    [SerializeField]
    private Button _CheckoutBtn;

    [SerializeField]
    protected Image _CheckoutBtnImage;

    [SerializeField]
    private Button _NavBarBtn = null;

    [SerializeField]
    private Button _BackBtn = null;

    [SerializeField]
    private TextMeshProUGUI _Title = null;

    [Inject]


    public Button CheckoutBtn => _CheckoutBtn;

    public Action OnBackButton
    {
        set
        {
            _OnBackButton = value;

            UpdateCheckoutButtonStatus();

            // _BackButton.onClick.RemoveAllListeners();
            // _BackButton.onClick.AddListener(() => {
            //     if (WindowController.Instance.IsScreenTransitionInProgress) return;

            //     Lambda.CallIfNotNull(value);
            // });

            // _BackButton.gameObject.SetActive(value != null);

        }
        get { return _OnBackButton; }
    }

    private Action _OnBackButton;





    protected void Start()
    {
        NavBarStack.Add(gameObject);

        UpdateCheckoutButtonStatus();


    }

    protected void OnDestroy()
    {
        NavBarStack.Remove(gameObject);
    }

    protected void UpdateCheckoutButtonStatus()
    {
       
    }

    public void OpenNavBar()
    {
        WindowController
            .Instance
            .ShowScreenOverlay(typeof(SideMenuScreenController), true);
    }

    public void OpenCheckoutPage()
    {
     
    }

    public void SetBarData(string title, bool backEnabled)
    {
        _Title.text = title;
        _BackBtn.gameObject.SetActive(backEnabled);
        _NavBarBtn.gameObject.SetActive(!backEnabled);
    }

    public void OnBackClicked()
    {
        _OnBackButton?.Invoke();
    }

    public LeanPulse notifbody;
    public Text notiftext;
    protected void Update()
    {
        if (NavBarStack.Count > 0 &&
            NavBarStack[NavBarStack.Count - 1] == this.gameObject &&
            Input.GetKeyDown(KeyCode.Escape) &&
            !WindowController.Instance.IsScreenTransitionInProgress)
        {

            Lambda.CallIfNotNull(_OnBackButton);
        }

        if (PlayerPrefs.HasKey("PendingNotif"))
        {
            notiftext.text = PlayerPrefs.GetString("PendingNotif");
            notifbody.Pulse();
            PlayerPrefs.DeleteKey("PendingNotif");
        }
    }

    public class Factory : Factory<NavBar> { }
}
