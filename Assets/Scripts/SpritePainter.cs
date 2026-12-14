using System.Collections;
using System.Collections.Generic;
using Unity.Collections;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.U2D;

public static class SpritePainter
{
    private static Dictionary<(string, string), Sprite> cache = new Dictionary<(string, string), Sprite>(); //sprite name and texture name are the key

    private const int totalCachedElements = 10;

    public static void Paint(SpriteRenderer rend, PaintBucket bucket)
    {
        Paint(rend, bucket.Sprite, bucket.Color);
    }

    public static void Paint(SpriteRenderer rend, Sprite paintSprite, Color color)
    {
        rend.color = new Color(color.r, color.g, color.b, rend.color.a);

        if (paintSprite == null) return;
        Texture2D texture = paintSprite.texture;

        //check for cache
        var key = (rend.sprite.name, texture.name);
        if (cache.ContainsKey(key))
        {
            rend.sprite = cache[key];
            return;
        }

        //Debug.Log("something new!" + key);
       // totalSize -= System.GC.GetTotalMemory(true);


        //rend.color = color;
        //rend.sprite.GetBones();
        Sprite sprite = rend.sprite;

        Texture2D newTexture = new Texture2D((int)sprite.rect.width, (int)sprite.rect.height, sprite.texture.format, false);
        Graphics.CopyTexture(sprite.texture, newTexture);

        var pattern = texture.GetPixels();
        var pixelData = newTexture.GetPixels(0, 0, newTexture.width, newTexture.height);

        float scalar = paintSprite.pixelsPerUnit / sprite.pixelsPerUnit;

        int j = 0;
        for (int y = 0; y < newTexture.height; y++)
        {
            for (int x = 0; x < newTexture.width; x++)
            {
                pixelData[j] *= pattern[(Mathf.RoundToInt(y * scalar) % texture.height) * texture.width + (Mathf.RoundToInt(x * scalar) % texture.width)];// texture.GetPixel(x % texture.width, y % texture.height);
                j++;
            }
        }
        newTexture.SetPixels(pixelData, 0);
        newTexture.Apply();

        //newTexture.SetPixels(sprite.texture.GetPixels(0, 0, newTexture.width, newTexture.height));

        rend.sprite = Sprite.Create(newTexture, sprite.rect, new Vector2(sprite.pivot.x / sprite.rect.width, sprite.pivot.y / sprite.rect.height), sprite.pixelsPerUnit);

        //rend.sprite.SetVertexCount(sprite.GetVertexCount());
        //rend.sprite.SetIndices(sprite.GetIndices());
        

        //rend.sprite.OverrideGeometry(sprite.vertices, sprite.triangles);
        //rend.sprite.SetVertexCount(sprite.GetVertexCount());


        /*Vector2[] spriteVertices = sprite.vertices;

        for (int i = 0; i < spriteVertices.Length; i++)
        {
            spriteVertices[i].x = Mathf.Clamp(
                (sprite.vertices[i].x - sprite.bounds.center.x -
                    (sprite.textureRectOffset.x / sprite.texture.width) + sprite.bounds.extents.x) /
                (2.0f * sprite.bounds.extents.x) * sprite.rect.width,
                0.0f, sprite.rect.width);

            spriteVertices[i].y = Mathf.Clamp(
                (sprite.vertices[i].y - sprite.bounds.center.y -
                    (sprite.textureRectOffset.y / sprite.texture.height) + sprite.bounds.extents.y) /
                (2.0f * sprite.bounds.extents.y) * sprite.rect.height,
                0.0f, sprite.rect.height);
        }*/
        //rend.sprite.OverrideGeometry(spriteVertices, sprite.triangles);

        //
        var vertexCount = sprite.GetVertexCount();
        var uvArr = new NativeArray<Vector2>(vertexCount, Allocator.Temp);
        var vertexArr = new NativeArray<Vector3>(vertexCount, Allocator.Temp);
        var tangentArr = new NativeArray<Vector4>(vertexCount, Allocator.Temp);
        var blendWeightArr = new NativeArray<BoneWeight>(vertexCount, Allocator.Temp);

        var uvRef = sprite.GetVertexAttribute<Vector2>(VertexAttribute.TexCoord0);
        var vertexRef = sprite.GetVertexAttribute<Vector3>(VertexAttribute.Position);
        var tangentRef = sprite.GetVertexAttribute<Vector4>(VertexAttribute.Tangent);
        var blendWeightRef = sprite.GetVertexAttribute<BoneWeight>(VertexAttribute.BlendWeight);
        for (var i = 0; i < vertexCount; ++i)
        {
            uvArr[i] = uvRef[i];
            vertexArr[i] = vertexRef[i];
            tangentArr[i] = tangentRef[i];
            blendWeightArr[i] = blendWeightRef[i];
        }

        rend.sprite.SetIndices(sprite.GetIndices());
        rend.sprite.SetVertexCount(sprite.GetVertexCount());
        rend.sprite.SetVertexAttribute(VertexAttribute.TexCoord0, uvArr);
        rend.sprite.SetVertexAttribute(VertexAttribute.Position, vertexArr);
        rend.sprite.SetVertexAttribute(VertexAttribute.Tangent, tangentArr);
        rend.sprite.SetVertexAttribute(VertexAttribute.BlendWeight, blendWeightArr);


        //

        /*var blendWeightArr = new NativeArray<BoneWeight>(sprite.vertices.Length, Allocator.Temp);
        var blendWeightRef = sprite.GetVertexAttribute<BoneWeight>(VertexAttribute.BlendWeight);

        for (var i = 0; i < blendWeightArr.Length; ++i)
            blendWeightArr[i] = blendWeightRef[i % blendWeightRef.Length];

        rend.sprite.SetVertexAttribute<BoneWeight>(VertexAttribute.BlendWeight, blendWeightArr);*/


        rend.sprite.SetBones(sprite.GetBones());
        rend.sprite.SetBindPoses(sprite.GetBindPoses());

        if (cache.Count == totalCachedElements)
        {
            cache.Clear();
            //totalSize = -System.GC.GetTotalMemory(true);
        }

        cache[key] = rend.sprite;

        //totalSize += System.GC.GetTotalMemory(true);
        //Debug.Log((totalSize / 1024/1024).ToString() + "MB");
    }
}
