using UnityEngine;

namespace hb.Cicada.UI
{

    public class MM_LineExtension : MonoBehaviour
    {
        [SerializeField] private GameObject line;

        private RectTransform _rt;
        private float _current = 0f;
        private const float _target = 1050f;
        private const float _speed = 500f;
        private bool _animating = true;

        private Vector2 _size;


        // Temporary *1*
        [SerializeField] GameObject operationalMenu;
        [SerializeField] GameObject graphicalMenu;

        void Start()
        {
            _rt = line.GetComponent<RectTransform>();

            _size = _rt.sizeDelta;
            _size.x = 0f;
            _rt.sizeDelta = _size;
        }

        void Update()
        {
            if (!_animating) return;

            _current += _speed * Time.deltaTime;
            if (_current >= _target)
            {
                _current = _target;
                _animating = false;

                // Temporary *1*.
                // Replace with "Press Any Key To Start".
                graphicalMenu.SetActive(false);
                operationalMenu.SetActive(true);


                Destroy(GetComponent<MM_LineExtension>());
            }

            _size.x = _current;
            _rt.sizeDelta = _size;
        }
    }
}
