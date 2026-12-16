using Sirenix.OdinInspector.Editor;
using UnityEditor;

[CustomEditor(typeof(EnemyData))]
public sealed class EnemyDataEditor : OdinEditor
{
    public override void OnInspectorGUI()
    {
        var data = (EnemyData)target;
        var previousId = data.EnemyId;

        base.OnInspectorGUI();

        if (previousId == data.EnemyId)
        {
            return;
        }

        EditorApplication.delayCall += () =>
        {
            if (data != null)
            {
                SOUltis.RenameAsset(data, "EnemyData", data.EnemyId);
            }
        };
    }
}
