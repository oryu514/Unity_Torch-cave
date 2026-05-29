using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;
using System.Collections.Generic;

public class EnemyHoverChanger : MonoBehaviour
{
    [Header("Camera")]
    public Camera cam;

    [Header("変化後Prefab")]
    public GameObject replacePrefab;

    [Header("判定半径")]
    public float searchRadius = 1.5f;

    [Header("Enemy Layer")]
    public LayerMask enemyLayer;

    [Header("Enemyが存在するZ")]
    public float enemyZ = 0f;

    [Header("戻るまでの秒数")]
    public float returnDelay = 3f;

    // 元Enemy → 変化後Object
    private Dictionary<GameObject, GameObject> replacedMap =
        new Dictionary<GameObject, GameObject>();

    // 戻りCoroutine管理
    private Dictionary<GameObject, Coroutine> returnCoroutines =
        new Dictionary<GameObject, Coroutine>();

    void Update()
    {
        DetectEnemies();
    }

    void DetectEnemies()
    {
        if (Mouse.current == null || cam == null)
            return;

        Vector3 mousePos =
            Mouse.current.position.ReadValue();

        // カメラからEnemy面までの距離
        float distance =
            enemyZ - cam.transform.position.z;

        mousePos.z = distance;

        // ワールド座標変換
        Vector3 worldPos =
            cam.ScreenToWorldPoint(mousePos);

        worldPos.z = enemyZ;

        // 判定
        Collider[] hits =
            Physics.OverlapSphere(
                worldPos,
                searchRadius,
                enemyLayer,
                QueryTriggerInteraction.Collide
            );

        // 現在範囲内のEnemy
        HashSet<GameObject> currentEnemies =
            new HashSet<GameObject>();

        foreach (Collider hit in hits)
        {
            GameObject enemy = hit.gameObject;

            currentEnemies.Add(enemy);

            // 未変換なら変換
            if (!replacedMap.ContainsKey(enemy))
            {
                ReplaceEnemy(enemy);
            }

            // 戻り待機中ならキャンセル
            if (returnCoroutines.ContainsKey(enemy))
            {
                StopCoroutine(returnCoroutines[enemy]);
                returnCoroutines.Remove(enemy);
            }
        }

        // 範囲外チェック
        List<GameObject> replacedEnemies =
            new List<GameObject>(replacedMap.Keys);

        foreach (GameObject enemy in replacedEnemies)
        {
            if (!currentEnemies.Contains(enemy))
            {
                // まだ戻りCoroutineがなければ開始
                if (!returnCoroutines.ContainsKey(enemy))
                {
                    Coroutine co =
                        StartCoroutine(ReturnAfterDelay(enemy));

                    returnCoroutines.Add(enemy, co);
                }
            }
        }
    }

    void ReplaceEnemy(GameObject enemy)
    {
        // 元Enemyを非表示
        enemy.SetActive(false);

        GameObject replaced =
            Instantiate(
                replacePrefab,
                enemy.transform.position,
                enemy.transform.rotation
            );

        replacedMap.Add(enemy, replaced);
    }

    IEnumerator ReturnAfterDelay(GameObject enemy)
    {
        yield return new WaitForSeconds(returnDelay);

        // 変化後Object削除
        if (replacedMap.ContainsKey(enemy))
        {
            if (replacedMap[enemy] != null)
            {
                Destroy(replacedMap[enemy]);
            }

            replacedMap.Remove(enemy);
        }

        // 元Enemy復活
        if (enemy != null)
        {
            enemy.SetActive(true);
        }

        returnCoroutines.Remove(enemy);
    }

    void OnDrawGizmos()
    {
        if (cam == null || Mouse.current == null)
            return;

        Vector3 mousePos =
            Mouse.current.position.ReadValue();

        float distance =
            enemyZ - cam.transform.position.z;

        mousePos.z = distance;

        Vector3 worldPos =
            cam.ScreenToWorldPoint(mousePos);

        worldPos.z = enemyZ;

        Gizmos.color = Color.red;

        Gizmos.DrawWireSphere(
            worldPos,
            searchRadius
        );
    }
}