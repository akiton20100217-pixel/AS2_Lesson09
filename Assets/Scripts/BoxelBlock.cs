using UnityEngine;

/// <summary>
/// 
/// </summary>
public class BoxelBlock : MonoBehaviour
{
    //------field------
    private int _blockType;

    //ブロックに属性を与える
    public void SetBlockType(int blockType)
    {
        _blockType = blockType;
    }

    /// <summary>
    /// 見た目の書き換え
    /// </summary>
    public void SetBlockMaterial()
    {
        Material mat = GetComponent<Renderer>().material;
        switch (_blockType)
        {
            case 0:
                mat.color = Color.white;
                break;
            
            case 1:
                mat.color = Color.saddleBrown;
                break;
            
            case 2:
                mat.color = Color.gray;
                break;
        }
    }
}

