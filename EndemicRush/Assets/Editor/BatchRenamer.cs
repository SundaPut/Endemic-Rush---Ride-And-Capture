using UnityEngine;
using UnityEditor;

public class BatchRenamer : EditorWindow
{
    private string suffix = "_Badak";

    // Menambahkan menu baru di bagian atas Unity
    [MenuItem("Tools/Batch Renamer (Akhiran)")]
    public static void ShowWindow()
    {
        GetWindow<BatchRenamer>("Batch Renamer");
    }

    private void OnGUI()
    {
        GUILayout.Label("Tambahkan Akhiran Pada File Terpilih", EditorStyles.boldLabel);
        
        // Kolom input teks
        suffix = EditorGUILayout.TextField("Akhiran Kata:", suffix);

        // Tombol eksekusi
        if (GUILayout.Button("Ganti Nama Sekarang!"))
        {
            int count = 0;
            foreach (Object obj in Selection.objects)
            {
                // Ambil path file
                string path = AssetDatabase.GetAssetPath(obj);
                
                // Ganti nama dengan menambahkan akhiran
                AssetDatabase.RenameAsset(path, obj.name + suffix);
                count++;
            }
            AssetDatabase.SaveAssets();
            Debug.Log($"[Batch Renamer] Berhasil mengganti {count} file!");
        }
    }
}