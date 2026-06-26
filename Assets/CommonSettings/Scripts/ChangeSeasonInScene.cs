using System.Collections.Generic;
using System.Linq;
using System;

using UnityEngine;

#if UNITY_EDITOR
using UnityEditor;
#endif

public class ChangeSeasonInScene : MonoBehaviour
{
    public enum SeasonTarget
    {
        Summer,
        Autumn,
        PreWinter,
        Winter
    }

    [Header("Season Configuration")]
    [Tooltip("Chọn mùa muốn chuyển đổi cho các cây trong Scene.")]
    public SeasonTarget targetSeason = SeasonTarget.Summer;

    [Header("Prefab Library")]
    [Tooltip("Bỏ tất cả các Prefab của các mùa vào đây để đối chiếu.")]
    public List<GameObject> prefabLibrary;

    [ContextMenu("Chuyển đổi mùa cho các Object ĐANG CHỌN")]
    public void ChangeSeasonForSelected()
    {
#if UNITY_EDITOR
        ProcessObjects(Selection.gameObjects);
#else
        Debug.LogWarning("Tính năng này chỉ chạy được trong Unity Editor!");
#endif
    }

    [ContextMenu("Chuyển đổi mùa cho TẤT CẢ Object trong Scene")]
    public void ChangeSeasonForAllInScene()
    {
        // Lấy tất cả các root gameobjects trong Scene hiện tại
        GameObject[] allObjects = FindObjectsByType<GameObject>(FindObjectsSortMode.None);
        ProcessObjects(allObjects);
    }

    private void ProcessObjects(GameObject[] objectsToProcess)
    {
        if (objectsToProcess == null || objectsToProcess.Length == 0)
        {
            Debug.LogWarning("Không có đối tượng nào để xử lý!");
            return;
        }

        // Tạo map tìm kiếm từ Prefab Library
        Dictionary<string, GameObject> prefabMap = prefabLibrary
            .Where(p => p != null)
            .ToDictionary(p => p.name, p => p);

        int changeCount = 0;

        // Lưu lại danh sách xử lý để tránh lỗi thay đổi mảng khi đang lặp
        List<GameObject> targets = new List<GameObject>(objectsToProcess);

        foreach (GameObject currentObj in targets)
        {
            if (currentObj == null) continue;

            string prefabName = "";

#if UNITY_EDITOR
            // Kiểm tra xem Object này có phải là một Prefab Instance không
            if (PrefabUtility.IsPartOfPrefabInstance(currentObj))
            {
                // Lấy Prefab gốc (Asset gốc) của Object này
                GameObject originalPrefab = PrefabUtility.GetCorrespondingObjectFromSource(currentObj);
                if (originalPrefab != null)
                {
                    prefabName = originalPrefab.name;
                }
            }
            else
            {
                // Nếu là Object thường (không phải prefab link), lấy tên của chính nó
                prefabName = currentObj.name;
            }
#else
            prefabName = currentObj.name;
#endif

            // Kiểm tra xem tên có bắt đầu bằng "spring_" không
            if (!string.IsNullOrEmpty(prefabName) && prefabName.StartsWith("Spring_", StringComparison.OrdinalIgnoreCase))
            {
                // Trích xuất phần tên gốc (ví dụ: "tree_a01")
                string baseName = prefabName.Substring("Spring_".Length);
                string targetPrefabName = "";

                switch (targetSeason)
                {
                    case SeasonTarget.Summer: targetPrefabName = "Summer_" + baseName; break;
                    case SeasonTarget.Autumn: targetPrefabName = "Autumn_" + baseName; break;
                    case SeasonTarget.PreWinter: targetPrefabName = "PreWinter_" + baseName; break;
                    case SeasonTarget.Winter: targetPrefabName = "Winter_" + baseName; break;
                }

                // Tìm kiếm Prefab mùa mới trong thư viện
                if (prefabMap.TryGetValue(targetPrefabName, out GameObject targetPrefab))
                {
                    // Lưu lại toàn bộ thông tin Transform hiện tại
                    Vector3 originalPosition = currentObj.transform.position;
                    Quaternion originalRotation = currentObj.transform.rotation;
                    Vector3 originalScale = currentObj.transform.localScale;
                    Transform originalParent = currentObj.transform.parent;
                    int siblingIndex = currentObj.transform.GetSiblingIndex(); // Giữ đúng vị trí xếp hàng trong Hierarchy

                    GameObject newObj;

#if UNITY_EDITOR
                    // Khởi tạo Prefab mới để thay thế
                    newObj = (GameObject)PrefabUtility.InstantiatePrefab(targetPrefab);
                    // Đăng ký thao tác Undo để có thể Ctrl + Z nếu muốn
                    Undo.RegisterCreatedObjectUndo(newObj, "Change Season Prefab");
#else
                    newObj = Instantiate(targetPrefab);
#endif

                    // Gán lại chính xác thông tin Transform
                    newObj.transform.SetParent(originalParent);
                    newObj.transform.position = originalPosition;
                    newObj.transform.rotation = originalRotation;
                    newObj.transform.localScale = originalScale;
                    newObj.transform.SetSiblingIndex(siblingIndex);
                    newObj.name = targetPrefabName;

#if UNITY_EDITOR
                    // Xóa object mùa cũ đi một cách an toàn trong Editor
                    Undo.DestroyObjectImmediate(currentObj);
#else
                    Destroy(currentObj);
#endif

                    changeCount++;
                }
                else
                {
                    Debug.LogWarning($"Tìm thấy cây hệ Spring '{prefabName}' nhưng không tìm thấy Prefab thay thế '{targetPrefabName}' trong thư viện!");
                }
            }
        }

        Debug.Log($"✅ Đã hoán đổi thành công {changeCount} cây sang mùa {targetSeason} trực tiếp trong Scene!");
    }
}