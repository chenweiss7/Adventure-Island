using UnityEngine;

public class ResetPosition : MonoBehaviour, IResettable
{
    private Vector3 _startPosition;

    private void Awake()
    {
        _startPosition = transform.position;
        GameResetManager.Instance?.Register(this);
    }

    public void ResetPlayerPosition()
    {
        transform.position = _startPosition;
    }

    public void ResetState() => ResetPlayerPosition();
}
