using UnityEngine;

[CreateAssetMenu(fileName = "NewArtefakData", menuName = "Arsip/Artefak Data")]
public class ArtefakData : ScriptableObject
{
    [Header("Data Detail Artefak")]
    public string artefakID;
    public string namaArtefak;
    public Sprite fotoArtefak;
    public string statusKelangkaan; 
    public string statusEnglish;
    
    [TextArea(4, 10)]
    public string deskripsiArtefak;
}