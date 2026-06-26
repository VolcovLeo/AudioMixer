using UnityEngine;
using UnityEngine.EventSystems;

public class ButtonHover : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    [SerializeField] private Animator _animator;

    private static readonly int IsHovered = Animator.StringToHash("IsHovered");

    private void Awake()
    {
        if (_animator == null)
            _animator = GetComponent<Animator>();
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (_animator == null) 
            return;

        _animator.SetBool(IsHovered, true);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        if (_animator == null) 
            return;

        _animator.SetBool(IsHovered, false);
    }
}
