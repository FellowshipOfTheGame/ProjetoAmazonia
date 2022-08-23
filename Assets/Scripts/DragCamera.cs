using UnityEngine;
using Cinemachine;

public class DragCamera : MonoBehaviour
{

    [SerializeField]
    private Camera cam;
    [SerializeField]
    private CinemachineVirtualCamera camAtual;
    
    private Vector3 _dragOrigin;

    [SerializeField]
    private SpriteRenderer tabuleiro;

    private float _tabuleiroMinX, _tabuleiroMaxX, _tabuleiroMinY, _tabuleiroMaxY;

    private void Awake(){
        var position = tabuleiro.transform.position;
        var bounds = tabuleiro.bounds;
        _tabuleiroMinX = (position.x - bounds.size.x) / 2f;
        _tabuleiroMaxX = (position.x + bounds.size.x) / 2f;

        _tabuleiroMinY = (position.y - bounds.size.y) / 2f;
        _tabuleiroMaxY = (position.y + bounds.size.y) / 2f;

    }


    void LateUpdate()
    {
        PanCamera();
    }

    private void PanCamera()
    {
        if (Input.GetMouseButtonDown(0))
            _dragOrigin = cam.ScreenToWorldPoint(Input.mousePosition);

        if (Input.GetMouseButton(0))
        {
            Vector3 difference = _dragOrigin - cam.ScreenToWorldPoint(Input.mousePosition);

            cam.transform.position = ClampCamera(cam.transform.position + difference);
            camAtual.transform.position = cam.transform.position;
        }
    }

    private Vector3 ClampCamera(Vector3 targetPosition){

        float camHeight = cam.orthographicSize; 
        float camWidth = cam.orthographicSize * cam.aspect;

        float minX = _tabuleiroMinX + camWidth;
        float maxX = _tabuleiroMaxX - camWidth;
        float minY = _tabuleiroMinY + camHeight;
        float maxY = _tabuleiroMaxY - camHeight;

        float newX = Mathf.Clamp(targetPosition.x, minX, maxX);
        float nexY = Mathf.Clamp(targetPosition.y, minY, maxY);

        return new Vector3(newX, nexY, targetPosition.z);

    }
    
}
