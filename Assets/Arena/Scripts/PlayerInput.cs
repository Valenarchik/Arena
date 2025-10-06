using Arena.GameEntity;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Arena
{
    [RequireComponent(typeof(Rigidbody))]
    public class PlayerInput : MonoBehaviour
    {
        [SerializeField] private Entity playerEntity;
        [SerializeField] private float rotationSpeed = 180;
        [SerializeField] private LayerMask enemyLayer;

        private Rigidbody rb;
        private MainControls inputActions;

        private Vector2 movementInput;
        private Vector2 mousePosition;

        private float nextTimeToFire;

        private void Awake()
        {
            rb = GetComponent<Rigidbody>();
            inputActions = new MainControls();
        }

        private void OnEnable()
        {
            inputActions.Enable();

            inputActions.Player.Move.performed += OnMove;
            inputActions.Player.Move.canceled += OnMove;

            inputActions.Player.MousePosition.performed += OnMousePosition;

            inputActions.Player.Fire.performed += OnFire;
        }

        private void OnDisable()
        {
            inputActions.Player.Move.performed -= OnMove;
            inputActions.Player.Move.canceled -= OnMove;

            inputActions.Player.MousePosition.performed -= OnMousePosition;

            inputActions.Player.Fire.performed -= OnFire;

            inputActions.Disable();
        }

        private void FixedUpdate()
        {
            HandleMovement();
            HandleRotation();
        }

        private void HandleMovement()
        {
            var movement = new Vector3(movementInput.x, 0f, movementInput.y) * playerEntity.Speed;

            rb.velocity = new Vector3(movement.x, rb.velocity.y, movement.z);
        }

        private void HandleRotation()
        {
            if (Camera.main == null)
            {
                return;
            }

            var ray = Camera.main.ScreenPointToRay(mousePosition);
            var groundPlane = new Plane(Vector3.up, Vector3.zero);

            if (groundPlane.Raycast(ray, out var distance))
            {
                var targetPoint = ray.GetPoint(distance);
                var direction = targetPoint - transform.position;
                direction.y = 0f;

                if (direction != Vector3.zero)
                {
                    var targetRotation = Quaternion.LookRotation(direction);
                    transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation,
                        rotationSpeed * Time.fixedDeltaTime);
                }
            }
        }

        private void OnMove(InputAction.CallbackContext context)
        {
            movementInput = context.ReadValue<Vector2>();
        }

        private void OnMousePosition(InputAction.CallbackContext context)
        {
            mousePosition = context.ReadValue<Vector2>();
        }

        private void OnFire(InputAction.CallbackContext context)
        {
            if (Camera.main == null)
            {
                return;
            }
            
            var ray = Camera.main.ScreenPointToRay(mousePosition);

            if (Physics.Raycast(ray, out var hit, 100f, enemyLayer))
            {
                var enemyEntity = hit.collider.GetComponent<Entity>();

                if (enemyEntity != null)
                {
                    KillEnemy(enemyEntity);
                }
            }
        }

        private void KillEnemy(Entity entity)
        {
            entity.Hp = 0;
        }
    }
}