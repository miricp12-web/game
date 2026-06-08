using UnityEngine;

public class character : MonoBehaviour
{
   [SerializeField] protected float vel;
    protected Vector2 inputMove;
    [SerializeField] protected float m_vida;
    protected float m_vidaActual;
    /// <summary>
    /// salto con Laser
    /// </summary>
    protected Rigidbody rb;
    [SerializeField] protected float fuerzaSalto;
    [SerializeField] protected Transform laserTag;

    private void Start()
    {
        m_vidaActual = m_vida;
    }
    protected bool EstaEnSuelo()
    {
        RaycastHit hit; 
        if(Physics.Raycast(laserTag.position, 
            Vector3.down,out hit,0.2f))
        {
            return hit.collider.CompareTag("Suelo");//True
        }
        return false;
    }
 
    void TakeDamage(float damage)
    {
        m_vidaActual -= damage;
        Debug.Log(m_vidaActual);
    }
    public void DamagePlayer(float damage)
    {
        TakeDamage(damage);
    }
    public void Die()
    {
        if (m_vidaActual <= 0)
        {
            Debug.Log(m_vidaActual);
            this.gameObject.SetActive(false);
        }
        else { }
    }
    public void Move()
    {
        Vector3 direction = new Vector3(inputMove.x,0,inputMove.y);
        transform.Translate(direction*vel*Time.deltaTime);
    }
    private void OnDrawGizmos()
    {
        Gizmos.color = Color.blue;
        Gizmos.DrawLine(laserTag.position,laserTag.position + Vector3.down * 0.2f); 
    }
}