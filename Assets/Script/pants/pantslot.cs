using UnityEngine;

public class pantslot : MonoBehaviour
{
    [SerializeField] private slot[] _attachedSlots;
    public Vector2Int gridPosition;

    public void OccupySlot()
    {
        foreach(var thisslot in _attachedSlots)
        {
            thisslot._isOccupied = true;
        }

    }

    public void SetSlotNotOccupied()
    {
        foreach(var thisslot in _attachedSlots)
        {
            thisslot._isOccupied = false;
        }
    }

    public bool IsSlotOccupied()
    {
        bool _isOccupied = false;

        foreach(var Thisslot in _attachedSlots)
        {
            if (Thisslot._isOccupied == true)
            {
                _isOccupied = true;
            }
        }
        return _isOccupied;

    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
