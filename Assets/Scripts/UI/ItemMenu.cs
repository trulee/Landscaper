using System.Collections.Generic;
using System.Linq;
using Unity.VisualScripting;
using UnityEngine;

public class ItemMenu : MonoBehaviour
{
    private List<ItemData> _allItems;
    [SerializeField] private Transform _contentParent;
    [SerializeField] private GameObject _menuItemPrefab;


    void Start()
    {
        _allItems = Resources.LoadAll<ItemData>("TestItems").ToList();

        foreach (ItemData item in _allItems)
        {
            Instantiate(_menuItemPrefab, _contentParent).GetComponent<MenuItemButton>().Init(item);
        }

    }
}
