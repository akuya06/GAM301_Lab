using UnityEngine;
using System.Collections;   

public class MoveThreeObjectsSquentially : MonoBehaviour
{
    [System.Serializable]
    public class ObjectTarget
    {
        public GameObject obj;
        public Vector3 targetPosition;
    }

    public ObjectTarget[] objectsToMove;
    public float moveDuration = 2f;

    private void Start()
    {
        StartCoroutine(MoveObjectsSequentially());
    }

    private IEnumerator MoveObjectsSequentially()
    {
        foreach (ObjectTarget item in objectsToMove)
        {
            if (item.obj != null)
            {
                yield return MoveObject(item.obj, item.targetPosition);
            }
        }
    }

    private IEnumerator MoveObject(GameObject obj, Vector3 targetPosition)
    {
        Vector3 startPosition = obj.transform.position;
        float elapsedTime = 0f;

        while (elapsedTime < moveDuration)
        {
            obj.transform.position = Vector3.Lerp(startPosition, targetPosition, (elapsedTime / moveDuration));
            elapsedTime += Time.deltaTime;
            yield return null;
        }

        obj.transform.position = targetPosition;
    }

    private void OnDrawGizmos()
    {
        if (objectsToMove == null) return;

        Color[] colors = { Color.red, Color.green, Color.blue, Color.yellow, Color.cyan, Color.magenta };

        for (int i = 0; i < objectsToMove.Length; i++)
        {
            if (objectsToMove[i].obj != null)
            {
                Gizmos.color = colors[i % colors.Length];
                Gizmos.DrawWireSphere(objectsToMove[i].targetPosition, 0.3f);
                Gizmos.DrawLine(objectsToMove[i].obj.transform.position, objectsToMove[i].targetPosition);
            }
        }
    }
}