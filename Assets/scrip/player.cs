
using UnityEngine;
using UnityEngine.InputSystem; 
public class player : character
{

    protected void Start()
    {
        rb=GetComponent<Rigidbody>();
        m_vidaActual = m_vida;
        Debug.Log(m_vidaActual);
    }

    void FixedUpdate()
    {
        Move();
        Die();
        EstaEnSuelo();
    }
    public void OnMove(InputValue inputValue)
    {
        inputMove = inputValue.Get<Vector2>();
    }

    public void OnJump(InputValue value)
    {
        if(value.isPressed && EstaEnSuelo())
        {
            rb.linearVelocity = new Vector3 (rb.linearVelocity.x, fuerzaSalto, rb.linearVelocity.z);
        }
    }
    void OnTriggerEnter(Collider collider)
    {
        if (collider.gameObject.CompareTag("Trampa"))
        {
            DamagePlayer(10);
        }
    }
   public virtual void Move()
    {
        base.Move();
    }

}
