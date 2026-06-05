using UnityEngine;
using System.Collections;
using System.Collections.Generic;

[System.Serializable]
public class CameraWaypoint
{
    public Transform point;
    public float duration = 1f;
    public float fov = 60f;
}

[System.Serializable]
public class CameraPath
{
    public string pathName;
    public AnimationCurve movementCurve = AnimationCurve.Linear(0, 0, 1, 1);
    public List<CameraWaypoint> waypoints = new List<CameraWaypoint>();
}

public class CameraTravelling : MonoBehaviour
{
    public Camera cam;
    public List<CameraPath> paths = new List<CameraPath>();

    CameraPath currentPath;
    int waypointIndex = 0;
    Coroutine moveRoutine;

    public void PlayPath(string pathName)
    {
        CameraPath newPath = paths.Find(p => p.pathName == pathName);

        if (newPath == null)
        {
            Debug.LogWarning("Path no encontrado: " + pathName);
            return;
        }

        currentPath = newPath;
        waypointIndex = 0;

        if (moveRoutine == null)
        {
            moveRoutine = StartCoroutine(PathRunner());
        }
    }

    IEnumerator PathRunner()
    {
        while (true)
        {
            if (currentPath == null || currentPath.waypoints.Count == 0)
            {
                yield return null;
                continue;
            }

            CameraWaypoint wp = currentPath.waypoints[waypointIndex];

            yield return MoveToWaypoint(wp, currentPath.movementCurve);

            waypointIndex++;

            if (waypointIndex >= currentPath.waypoints.Count)
                waypointIndex = currentPath.waypoints.Count - 1;
        }
    }

    IEnumerator MoveToWaypoint(CameraWaypoint wp, AnimationCurve curve)
    {
        Vector3 startPos = cam.transform.position;
        Quaternion startRot = cam.transform.rotation;
        float startFov = cam.fieldOfView;

        float time = 0f;

        while (time < wp.duration)
        {
            float t = time / wp.duration;
            float curvedT = curve.Evaluate(t);

            cam.transform.position = Vector3.Lerp(startPos, wp.point.position, curvedT);
            cam.transform.rotation = Quaternion.Slerp(startRot, wp.point.rotation, curvedT);
            cam.fieldOfView = Mathf.Lerp(startFov, wp.fov, curvedT);

            time += Time.deltaTime;
            yield return null;
        }

        cam.transform.position = wp.point.position;
        cam.transform.rotation = wp.point.rotation;
        cam.fieldOfView = wp.fov;
    }
}