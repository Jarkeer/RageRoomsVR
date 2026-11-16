using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class Rompible : MonoBehaviour
{
    [SerializeField] float velocidadMinima = 5f;
    [SerializeField] bool rompeAlOtro = false;
    [SerializeField] int divisiones = 1; 
    [SerializeField] float fuerza = 3f;     
    [SerializeField] float tiempoVida = 4f;    
    bool roto;

    void Reset()
    {
        if (!TryGetComponent<Collider>(out _))
            gameObject.AddComponent<BoxCollider>();
    }

    void Awake()
    {
        if (!TryGetComponent<Collider>(out _))
            gameObject.AddComponent<BoxCollider>();
    }

    void OnCollisionEnter(Collision c)
    {
        if (c.relativeVelocity.magnitude < velocidadMinima) return;

        Vector3 punto = c.GetContact(0).point;

        if (rompeAlOtro && c.gameObject.TryGetComponent(out Rompible otro))
            otro.Romper(punto);

        Romper(punto);
    }

    public void Romper(Vector3 punto)
    {
        if (roto) return;
        roto = true;

        var rend = GetComponentInChildren<Renderer>();
        if (rend != null) CrearPedazos(rend, punto);

        Destroy(gameObject);
    }

    void CrearPedazos(Renderer rend, Vector3 punto)
    {
        Bounds b = rend.bounds;
        Vector3 tam = b.size / divisiones;

        for (int x = 0; x < divisiones; x++)
            for (int y = 0; y < divisiones; y++)
                for (int z = 0; z < divisiones; z++)
                {
                    Vector3 pos = b.min + new Vector3((x + 0.5f) * tam.x, (y + 0.5f) * tam.y, (z + 0.5f) * tam.z);

                    var p = GameObject.CreatePrimitive(PrimitiveType.Cube);
                    p.transform.SetPositionAndRotation(pos, Random.rotation);
                    p.transform.localScale = tam * Random.Range(0.6f, 1f);
                    p.GetComponent<Renderer>().sharedMaterial = rend.sharedMaterial;

                    var rb = p.AddComponent<Rigidbody>();
                    rb.mass = 0.05f;
                    rb.AddExplosionForce(fuerza, punto, b.size.magnitude, 0.2f, ForceMode.Impulse);

                    Destroy(p, tiempoVida);
                }
    }
}