
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;
using TMPro;

namespace HeartQuestAR.HeartMemory
{
    [DefaultExecutionOrder(-10000)]
    public class HeartMemoryARPlacement : MonoBehaviour
    {
        [Header("AR References")]
        [SerializeField] private ARRaycastManager raycastManager;
        [SerializeField] private HeartMemoryARGame gameManager;
        [SerializeField] private TMP_Text instructionText;

        [Header("Desktop Test Mode")]
        [SerializeField] private bool desktopTestMode = true;
        [SerializeField] private GameObject desktopTestEnvironment;
        [SerializeField] private Transform desktopSpawnPoint;
        [SerializeField] private Camera desktopCamera;

        [Header("AR Objects")]
        [SerializeField] private GameObject arSession;
        [SerializeField] private GameObject xrOrigin;

        private static readonly List<ARRaycastHit> hits =
            new List<ARRaycastHit>();

        private bool cardsPlaced = false;

        private void Awake()
        {
#if UNITY_EDITOR
            if (desktopTestMode)
            {
                if (arSession != null)
                    arSession.SetActive(false);

                if (xrOrigin != null)
                    xrOrigin.SetActive(false);
            }
#else
            if (desktopTestEnvironment != null)
                desktopTestEnvironment.SetActive(false);
#endif
        }

        private void Start()
        {
#if UNITY_EDITOR
            if (desktopTestMode)
            {
                if (desktopSpawnPoint == null ||
                    desktopCamera == null ||
                    gameManager == null)
                {
                    Debug.LogError(
                        "Desktop test mode: Missing references.",
                        this
                    );
                    return;
                }

                gameManager.SetInputCamera(desktopCamera);
                gameManager.StartGame(desktopSpawnPoint);

                cardsPlaced = true;

                if (instructionText != null)
                    instructionText.text =
                        "CLICK THE CARDS TO FIND THE PAIRS!";

                Debug.Log("Heart Memory: Desktop test started!");
                return;
            }
#endif
        }



        private void Update()
        {
            if (cardsPlaced ||
                raycastManager == null ||
                gameManager == null)
                return;

            if (!TryGetPressPosition(out Vector2 screenPosition))
                return;

            if (!raycastManager.Raycast(
                screenPosition,
                hits,
                TrackableType.PlaneWithinPolygon))
            {
                if (instructionText != null)
                    instructionText.text = "Apunta a una mesa y toca para colocar las cartas.";

                return;
            }

            // Obtener el gestor de planos
            ARPlaneManager planeManager = xrOrigin != null
                ? xrOrigin.GetComponent<ARPlaneManager>()
                : null;

            // Comprobar si ARKit permite clasificar superficies
            bool supportsClassification =
                planeManager != null &&
                planeManager.descriptor != null &&
                planeManager.descriptor.supportsClassification;

            if (!supportsClassification)
            {
                Debug.LogError(
                    "ARKit plane classification is not supported."
                );

                if (instructionText != null)
                    instructionText.text =
                        "No se puede identificar el tipo de superficie.";

                return;
            }

            ARPlane selectedPlane = null;
            Pose selectedPose = default;

            // Buscar una mesa entre todos los planos detectados
            for (int i = 0; i < hits.Count; i++)
            {
                ARPlane plane = hits[i].trackable as ARPlane;

                if (plane == null)
                    continue;

                if (plane.alignment != PlaneAlignment.HorizontalUp)
                    continue;

                // Aceptar exclusivamente superficies clasificadas como mesa
                if ((plane.classifications & PlaneClassifications.Table) == 0)
                    continue;

                selectedPlane = plane;
                selectedPose = hits[i].pose;
                break;
            }

            // Todavía no se ha reconocido una mesa
            if (selectedPlane == null)
            {
                if (instructionText != null)
                    instructionText.text =
                        "Escanea una mesa unos segundos y vuelve a tocarla.";

                return;
            }

            // Obtener la cámara AR
            Camera arCamera = xrOrigin != null
                ? xrOrigin.GetComponentInChildren<Camera>()
                : Camera.main;

            // Normal de la mesa
            Vector3 normal = selectedPlane.normal;

            // Orientar la cara superior hacia la cámara
            if (arCamera != null &&
                Vector3.Dot(
                    normal,
                    arCamera.transform.position - selectedPose.position
                ) < 0f)
            {
                normal = -normal;
            }

            Quaternion boardRotation = selectedPose.rotation;

            if (arCamera != null)
            {
                // Alinear el ancho del tablero con la derecha de la pantalla
                Vector3 right = Vector3.ProjectOnPlane(
                    arCamera.transform.right,
                    normal
                ).normalized;

                if (right.sqrMagnitude < 0.001f)
                {
                    right = Vector3.ProjectOnPlane(
                        arCamera.transform.up,
                        normal
                    ).normalized;
                }

                if (right.sqrMagnitude > 0.001f)
                {
                    Vector3 forward =
                        Vector3.Cross(right, normal).normalized;

                    boardRotation =
                        Quaternion.LookRotation(forward, normal);
                }
            }

            // Crear el tablero sobre la mesa
            GameObject root = new GameObject("ARCardsRoot");

            root.transform.SetPositionAndRotation(
                selectedPose.position,
                boardRotation
            );

            gameManager.StartGame(root.transform);

            cardsPlaced = true;

            Debug.Log(
                "Heart Memory AR: Table detected. Cards spawned."
            );

            if (instructionText != null)
                instructionText.text = "Find the 6 matching pairs!";
        }



        private bool TryGetPressPosition(out Vector2 position)
        {
            if (Touchscreen.current != null &&
                Touchscreen.current.primaryTouch.press.wasPressedThisFrame)
            {
                position = Touchscreen.current.primaryTouch
                    .position.ReadValue();

                return true;
            }

            if (Mouse.current != null &&
                Mouse.current.leftButton.wasPressedThisFrame)
            {
                position = Mouse.current.position.ReadValue();

                return true;
            }

            position = Vector2.zero;
            return false;
        }
    }
}
