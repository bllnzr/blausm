using UnityEngine;
using Zenject;

public class NewCardCreationController : MonoBehaviour
{
    [SerializeField]
    protected RectTransform _ViewContainer;

    [Inject]
    protected CreationProgressBar.Factory _CreationProgressBarFactory;

    [Inject]
    protected NavBar.Factory _NavBarFactory;

    public RectTransform ViewContainer => _ViewContainer;

    public CreationProgressBar ProgressBar => _ProgressBarFactory;

    public NavBar NavBar => _NavBar;

    public JivebirdCreationModel JBModel => _JBModel;

    private CreationProgressBar _ProgressBarFactory;

    private NavBar _NavBar;

    private JivebirdCreationModel _JBModel;

    private bool _IsInitialised;

    [Inject]
    protected void Inject() { }

    protected void OnEnable() { }

    protected void OnDisable()
    {
        TinyTokenManager
            .Instance
            .UnregisterAll(this);
    }

    public void Setup()
    {
        if (_IsInitialised) return;

        // reset playmaker        
        InitModel();

        _NavBar =
            _NavBarFactory.Create();
        _NavBar
            .transform
            .SetParent(transform, false);

        _ProgressBarFactory =
            _CreationProgressBarFactory.Create();
        _ProgressBarFactory
            .transform
            .SetParent(transform, false);

        _IsInitialised = true;
    }

    public void InitModel()
    {
        _JBModel = new JivebirdCreationModel();
    }

    public void Cleanup()
    {
        if (!_IsInitialised) return;

        Destroy(_NavBar.gameObject);
        Destroy(_ProgressBarFactory.gameObject);

        _IsInitialised = false;
    }
}
