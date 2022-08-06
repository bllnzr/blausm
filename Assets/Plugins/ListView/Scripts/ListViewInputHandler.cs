using UnityEngine;       

namespace ListView {
    public abstract class ListViewInputHandler : MonoBehaviour {                              
        public ListViewControllerBase listView;

        void Update() {
            HandleInput();
        }

        protected abstract void HandleInput();
    }

    public abstract class ListViewScroller : ListViewInputHandler {
        protected bool m_Scrolling;
        protected Vector3 m_StartPosition;
        protected float m_StartOffset;

        [SerializeField] 
        protected float _ScrollMultip = 1.0f;

        [SerializeField] 
        protected RectTransform _FullScreenContainer;
        
        protected float _Height;

        private float _TotalScroll;

        public float TotalScroll => _TotalScroll;

        protected void Awake() {
            _Height = _FullScreenContainer.GetComponentInParent<RectTransform>().sizeDelta.y;
        }
        
        protected void StartScrolling(Vector3 start) {
            if (m_Scrolling)
                return;
            
            _TotalScroll = 0.0f;
            m_Scrolling = true;
            m_StartPosition = start;
            m_StartOffset = listView.scrollOffset;                
                Mathf.Clamp(listView.scrollOffset, 
                    listView.MinScroll + 0.00001f, 
                    listView.MaxScroll - 0.00001f);
        }

        protected virtual void Scroll(Vector3 position) {
            if (!m_Scrolling) return;

            var mouseMovDelta = position.y - m_StartPosition.y;

            _TotalScroll += Mathf.Abs(mouseMovDelta);
            
            listView.scrollOffset =
                m_StartOffset +
                mouseMovDelta / Screen.height * _Height; 
            
            listView.scrollOffset = Mathf.Clamp(listView.scrollOffset, 
                listView.MinScroll, 
                listView.MaxScroll);                        
        }

        protected virtual void StopScrolling() {
            m_Scrolling = false;
        }
    }
}