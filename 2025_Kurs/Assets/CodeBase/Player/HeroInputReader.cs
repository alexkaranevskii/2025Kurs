using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class HeroInputReader : MonoBehaviour
{
    [SerializeField] private Hero _hero;

    private string messHit = "Стреляю";
    private void Awake()
    {
        _hero = GetComponent<Hero>();
    }

    public void OnHorizontalMovement(InputAction.CallbackContext context)
    {
        var direction = context.ReadValue<Vector2>();
        _hero.SetDirection(direction);
    }

    public void OnMouseLftClick(InputAction.CallbackContext context)
    {
        if (context.canceled)
        {
            _hero.SaySomething(messHit);
        }
    }

    public void OnInteract(InputAction.CallbackContext context)
    {
        if (context.canceled)
        {
            _hero.Interact();
        }

    }

    public void OnAttack(InputAction.CallbackContext context)
    {
        if (context.canceled)
        {
            _hero.Attack();
        }
    }
}







/*
void Update()
{
    var horizontal = Input.GetAxis("Horizontal");
    _hero.SetDirection(horizontal);

    if (Input.GetButtonUp("Fire1"))
    {
        // Вызовем метод SaySomething - "Что то говорит"
        _hero.SaySomething();
    }

}   
*/


/*
       if (Input.GetKey(KeyCode.A))
       {
           _hero.SetDirection(-1);
       }
       else if (Input.GetKey(KeyCode.D))
       {
           _hero.SetDirection(1);
       }
       else 
       {
           _hero.SetDirection(0);
       }

       if (Input.GetButtonUp("Fire1"))
       {
           _hero.SaySomething();
       }
       */
