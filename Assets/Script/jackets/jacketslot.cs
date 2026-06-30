using UnityEngine;

public class jacketslot : MonoBehaviour
{
    [SerializeField] private slot[] _attachedSlots;
    private bool _jacketHere = false;
    public Vector2Int gridPosition;

    public void jacketHere()
    {
        _jacketHere = true;
        Debug.Log("yes this jacket is here");
    }

    public void jacketNotHere()
    {
        _jacketHere = false;
    }

    public void OccupySlot()
    {
        foreach (var thisslot in _attachedSlots)
        {
            thisslot._isOccupied = true;
        }
        jacketHere();

    }
    public void SetSlotNotOccupied()
    {
        foreach ( var thisslot in _attachedSlots)
        {
            thisslot._isOccupied = false;
        }
    }

    public bool IsSlotOccupied()
    {
        bool _isOccupied = false;
        foreach (var thisslot in _attachedSlots)
        {
            if (thisslot._isOccupied == true)
            {
                _isOccupied = true;
            }
        }
        return _isOccupied;
    }

}
