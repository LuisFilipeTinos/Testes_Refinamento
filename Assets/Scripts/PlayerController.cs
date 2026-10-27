using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody))]
public class PlayerController : MonoBehaviour
{
    public GameManager gameManager;
    public float velocidade = 6f;
    public float forcaPulo = 8f;

    private Rigidbody rb;
    private InputAction moverAction;
    private InputAction pularAction;
    private Vector3 posicaoInicial;
    private Vector2 entrada;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        posicaoInicial = transform.position;

        moverAction = new InputAction("Mover");
        moverAction.AddCompositeBinding("2DVector")
            .With("Up", "<Keyboard>/w")
            .With("Down", "<Keyboard>/s")
            .With("Left", "<Keyboard>/a")
            .With("Right", "<Keyboard>/d");
        moverAction.AddCompositeBinding("2DVector")
            .With("Up", "<Keyboard>/upArrow")
            .With("Down", "<Keyboard>/downArrow")
            .With("Left", "<Keyboard>/leftArrow")
            .With("Right", "<Keyboard>/rightArrow");

        pularAction = new InputAction("Pular", InputActionType.Button, "<Keyboard>/space");
    }

    void OnEnable()
    {
        moverAction.Enable();
        pularAction.Enable();
    }

    void OnDisable()
    {
        moverAction.Disable();
        pularAction.Disable();
    }

    void Start()
    {
        gameManager.IniciarPartida();
    }

    void Update()
    {
        entrada = moverAction.ReadValue<Vector2>();

        if (pularAction.WasPressedThisFrame() && EstaNoChao())
        {
            rb.AddForce(Vector3.up * forcaPulo, ForceMode.Impulse);
        }
    }

    void FixedUpdate()
    {
        Vector3 v = RigidbodyCompat.GetVelocity(rb);
        v.x = entrada.x * velocidade;
        v.z = entrada.y * velocidade;
        RigidbodyCompat.SetVelocity(rb, v);
    }

    bool EstaNoChao()
    {
        return Physics.Raycast(transform.position, Vector3.down, 1.1f);
    }

    void OnCollisionEnter(Collision colisao)
    {
        if (colisao.gameObject.GetComponent<Inimigo>() != null)
        {
            gameManager.PerderVida();
            Respawn();
        }
    }

    public void Respawn()
    {
        transform.position = posicaoInicial;
        rb.position = posicaoInicial;
        RigidbodyCompat.SetVelocity(rb, Vector3.zero);
    }
}
