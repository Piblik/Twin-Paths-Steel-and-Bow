using NavMeshPlus.Components;
using UnityEngine;

public class NavMeshSurfaceManagement : MonoBehaviour
{
    public static NavMeshSurfaceManagement Instance {  get; private set; }

    private NavMeshSurface _navMeshSurface;
    private bool _needsRebake = false;

    private void Awake()
    {
        Instance = this;
        _navMeshSurface = GetComponent<NavMeshSurface>();
        _navMeshSurface.hideEditorLogs = true;
    }

    public void RebakeNavMeshSurface()
    {
        _needsRebake = true;
    }

    public void RebakeNextFrame()
    {
        StartCoroutine(RebakeCoroutine());
    }

    private System.Collections.IEnumerator RebakeCoroutine()
    {
        yield return null;
        _navMeshSurface.BuildNavMesh();
    }
}
