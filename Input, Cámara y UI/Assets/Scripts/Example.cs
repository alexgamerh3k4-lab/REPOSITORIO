using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class Example : MonoBehaviour
{
    [SerializeField] InputAction moveAction;
    [SerializeField] public float velocidad = 5f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //NO se puede usar un getcomponent con el inputaction. Ya que este ultimo no es un componente
        moveAction = InputSystem.actions.FindAction("Movement");
    }

    private void OnEnable()
    {
        
    }

    private void OnDisable()
    {
        
    }
    // Update is called once per frame
    void Update()
    {
        Vector2 moveValue = moveAction.ReadValue<Vector2>();

    }
}
