using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class Rompible : MonoBehaviour
{
    [Header("Resistencia")]
    [SerializeField] float velocidadMinima = 3.5f;
    [SerializeField] int golpesParaRomper = 1;
    [SerializeField] bool soloRomperConArmas = false; 
    [SerializeField] bool rompeAlOtro = false;

    [Header("Fragmentación")]
    [Tooltip("2 = 8 pedazos, 3 = 27 pedazos. No subas de 3 en VR Android para evitar lag.")]
    [Range(1, 3)]
    [SerializeField] int divisiones = 2;
    [SerializeField] float fuerza = 3f;
    [SerializeField] float tiempoVida = 4f;

    [Header("Audio (Opcional)")]
    [SerializeField] AudioClip sonidoGolpe;
    [SerializeField] AudioClip sonidoRotura;

    private int golpesActuales = 0;
    private bool roto = false;
    private float ultimoGolpeTiempo = 0f;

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
        if (roto) return;

        if (Time.time - ultimoGolpeTiempo < 0.15f) return;

        float fuerzaImpacto = c.relativeVelocity.magnitude;
        Recogible objetoQueGolpea = c.gameObject.GetComponentInParent<Recogible>();

        if (soloRomperConArmas && (objetoQueGolpea == null || !objetoQueGolpea.esArma))
            return;

        if (objetoQueGolpea != null && objetoQueGolpea.esArma)
        {
            fuerzaImpacto *= objetoQueGolpea.multiplicadorImpacto;
        }

        if (fuerzaImpacto < velocidadMinima) return;

        ultimoGolpeTiempo = Time.time;
        Vector3 punto = c.GetContact(0).point;

        if (objetoQueGolpea != null)
            objetoQueGolpea.EnviarVibracion();

        golpesActuales++;

        if (golpesActuales >= golpesParaRomper)
        {
            if (rompeAlOtro && c.gameObject.TryGetComponent(out Rompible otro))
                otro.Romper(punto);

            Romper(punto);
        }
        else if (sonidoGolpe != null)
        {
            AudioSource.PlayClipAtPoint(sonidoGolpe, punto);
        }
    }

    public void Romper(Vector3 punto)
    {
        if (roto) return;
        roto = true;

        if (sonidoRotura != null)
            AudioSource.PlayClipAtPoint(sonidoRotura, punto);

        var rend = GetComponentInChildren<Renderer>();
        if (rend != null) CrearPedazos(rend, punto);

        Destroy(gameObject);
    }

    void CrearPedazos(Renderer rend, Vector3 punto)
    {
        Bounds b = rend.bounds;
        Vector3 tam = b.size / divisiones;

        for (int x = 0; x < divisiones; x++)
        {
            for (int y = 0; y < divisiones; y++)
            {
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
    }
}