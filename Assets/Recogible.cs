using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

[RequireComponent(typeof(Rigidbody))]
[RequireComponent(typeof(XRGrabInteractable))]
public class Recogible : MonoBehaviour
{
    [Header("Configuración de Arma")]
    public bool esArma = false;
    public float multiplicadorImpacto = 2f;

    [Header("Feedback Háptico (Vibración)")]
    [Range(0f, 1f)] public float intensidadHaptica = 0.6f;
    public float duracionHaptica = 0.15f;

    private XRGrabInteractable grabInteractable;
    private Rigidbody rb;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        grabInteractable = GetComponent<XRGrabInteractable>();

        grabInteractable.movementType = XRBaseInteractable.MovementType.VelocityTracking;

        rb.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
    }

    public void EnviarVibracion()
    {
        if (grabInteractable.isSelected &&
            grabInteractable.firstInteractorSelecting is XRBaseControllerInteractor controllerInteractor)
        {
            controllerInteractor.SendHapticImpulse(intensidadHaptica, duracionHaptica);
        }
    }
}