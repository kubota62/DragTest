using UnityEngine;

public interface IDataCollection
{
    public void OnAdd(GameObject dragObject);
    public void OnDelete(GameObject dragObject);
}
