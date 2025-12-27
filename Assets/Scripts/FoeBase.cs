using JetBrains.Annotations;
using UnityEngine;

/// <summary>
/// Script base para enemigos
/// 
/// protected indica que un dato o funcion sea unicamente accesible por objetos hijos
/// public indica que es accesible desde cualquier script
/// 
/// 
/// en c# se usa "virtual" al definir una funcion para declarar que objetos hijo heredan esa funcion y la pueden modificar
/// en el codigo del objeto hijo se declara la modificacion de la funcion con "override" en lugar de "virtual"
/// OJO: sin "virtual" no se puede hacer "override"
/// </summary>
public class FoeBase : MonoBehaviour
{
    protected Rigidbody2D rb;
    protected SpriteRenderer sprite;

    public int hp = 1;
    public int damage = 1;

    protected virtual void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        sprite = GetComponent<SpriteRenderer>();
    }

    // TakeDamage es public para ser accesible en cualquier script como metodo
    // ej: enemigo.taketamage(1);
    public virtual void TakeDamage(int amount)
    {
        hp -= amount;
        if (hp <= 0) {
            Die();
        }
    }

    protected virtual void Die()
    {
        Destroy(gameObject);
    }
}
