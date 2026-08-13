using UnityEngine;

[CreateAssetMenu(fileName = "NewBuildingData", menuName = "Arsip/Building Data")]
public class BuildingData : ScriptableObject
{
    [Header("Data Detail Building")]
    public string buildingID;
    public string namaBuilding;
    public Sprite fotoBuilding;
    public string AsalBuilding; 
    public string statusEnglish;
    
    [TextArea(4, 10)]
    public string deskripsiBuilding;
}