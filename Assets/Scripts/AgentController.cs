using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;

public class AgentController : MonoBehaviour
{
    public float moveSpeed = 5f;
    public Transform targetPoint;
    public GridPathfinding gridManager;

    private Coroutine followPathCoroutine;
    private LineRenderer lineRenderer;

    void Start()
    {
        lineRenderer = GetComponent<LineRenderer>();
    }

    void Update()
    {
        float horizontal = 0f;
        float vertical = 0f;

        if (Keyboard.current != null)
        {
            if (Keyboard.current.aKey.isPressed || Keyboard.current.leftArrowKey.isPressed) horizontal = -1f;
            if (Keyboard.current.dKey.isPressed || Keyboard.current.rightArrowKey.isPressed) horizontal = 1f;
            if (Keyboard.current.wKey.isPressed || Keyboard.current.upArrowKey.isPressed) vertical = 1f;
            if (Keyboard.current.sKey.isPressed || Keyboard.current.downArrowKey.isPressed) vertical = -1f;
        }

        Vector3 movement = new Vector3(horizontal, 0f, vertical).normalized * moveSpeed * Time.deltaTime;

        if (movement.magnitude > 0)
        {
            if (followPathCoroutine != null) StopCoroutine(followPathCoroutine);
            transform.Translate(movement, Space.World);
            Debug.Log("Vị trí Agent: " + transform.position);
        }

        if (Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            if (targetPoint != null && gridManager != null)
            {
                Debug.Log("Đang tìm đường A*...");
                gridManager.FindPath(transform.position, targetPoint.position);

                if (gridManager.path != null && gridManager.path.Count > 0)
                {
                    if (followPathCoroutine != null) StopCoroutine(followPathCoroutine);
                    DrawPathLine();
                    followPathCoroutine = StartCoroutine(FollowPathRoutine());
                }
                else
                {
                    Debug.LogWarning("Không tìm thấy đường đi hợp lệ!");
                }
            }
        }

        if (gridManager != null && gridManager.path != null && gridManager.path.Count > 0)
        {
            Vector3 prevPos = transform.position;
            foreach (Node node in gridManager.path)
            {
                Debug.DrawLine(prevPos, node.worldPosition, Color.blue, 0.1f);
                prevPos = node.worldPosition;
            }
        }
    }

    IEnumerator FollowPathRoutine()
    {
        Debug.Log("Agent bắt đầu tự động di chuyển theo đường đi A*!");
        int targetIndex = 0;
        Vector3 currentWaypoint = gridManager.path[0].worldPosition;

        while (true)
        {
            Vector3 agentPosXZ = new Vector3(transform.position.x, 0, transform.position.z);
            Vector3 waypointXZ = new Vector3(currentWaypoint.x, 0, currentWaypoint.z);

            if (Vector3.Distance(agentPosXZ, waypointXZ) < 0.2f)
            {
                targetIndex++;
                if (targetIndex >= gridManager.path.Count)
                {
                    Debug.Log("Đã đến đích thành công!");
                    if (lineRenderer != null) lineRenderer.positionCount = 0;
                    yield break;
                }
                currentWaypoint = gridManager.path[targetIndex].worldPosition;
            }

            Vector3 direction = (currentWaypoint - transform.position).normalized;
            direction.y = 0;
            transform.Translate(direction * moveSpeed * Time.deltaTime, Space.World);
            yield return null;
        }
    }

        void DrawPathLine()
    {
        if (lineRenderer == null) return;
        lineRenderer.positionCount = gridManager.path.Count + 1;
        lineRenderer.SetPosition(0, transform.position);
        for (int i = 0; i < gridManager.path.Count; i++)
        {
            lineRenderer.SetPosition(i + 1, gridManager.path[i].worldPosition + Vector3.up * 0.1f);
        }
    }

}