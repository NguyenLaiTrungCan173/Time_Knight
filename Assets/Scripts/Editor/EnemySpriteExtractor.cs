#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;

public static class EnemySpriteExtractor
{
    private const string OutDir = "Assets/Art/Characters/Enemies/RichDistrict/Extracted/";

    private struct FrameRect
    {
        public string Name;
        public int X0, X1, YBot, YTop;
        public bool AlignFeet;

        public FrameRect(string name, int x0, int x1, int yBot, int yTop, bool alignFeet = true)
        {
            Name = name;
            X0 = x0;
            X1 = x1;
            YBot = yBot;
            YTop = yTop;
            AlignFeet = alignFeet;
        }
    }

    public static void ExtractAll()
    {
        Directory.CreateDirectory(Path.GetFullPath(OutDir));

        ExtractNoble1();
        ExtractNoble2();
        ExtractCrazedServant();
        ExtractButcherElite();
        ExtractBossBaron();
        CreateVfxSprites();

        AssetDatabase.Refresh();
        Debug.Log("All enemy & boss sprite sheets extracted cleanly!");
    }

    // 1. Quý tộc cơ khí 1 (Đã xoá nền.png)
    private static void ExtractNoble1()
    {
        const string src = "Assets/Art/Characters/Enemies/RichDistrict/Source/Normal/Đã xoá nền.png";
        var frames = new List<FrameRect>
        {
            new FrameRect("idle_0", 57, 281, 1881, 2198),

            new FrameRect("walk_0", 47, 357, 1433, 1763),
            new FrameRect("walk_1", 394, 600, 1433, 1763),
            new FrameRect("walk_2", 686, 883, 1433, 1763),
            new FrameRect("walk_3", 950, 1241, 1433, 1763),

            new FrameRect("attack_0", 25, 277, 947, 1325),
            new FrameRect("attack_1", 317, 572, 947, 1325),
            new FrameRect("attack_2", 594, 902, 947, 1325),
            new FrameRect("attack_3", 903, 1147, 947, 1325),
            new FrameRect("attack_4", 1148, 1486, 947, 1325),
            new FrameRect("attack_5", 1497, 1771, 947, 1325),

            new FrameRect("hurt_0", 18, 326, 434, 807),
            new FrameRect("hurt_1", 359, 680, 434, 807),
            new FrameRect("hurt_2", 715, 1021, 434, 807),
            new FrameRect("hurt_3", 1049, 1350, 434, 807),

            new FrameRect("dead_0", 27, 336, 18, 299),
            new FrameRect("dead_1", 359, 671, 18, 299),
            new FrameRect("dead_2", 692, 1029, 18, 299),
            new FrameRect("dead_3", 1047, 1420, 18, 299),
            new FrameRect("dead_4", 1439, 1778, 18, 299)
        };

        BuildSheet(src, OutDir + "Noble1_Sheet.png", frames, 5, 4, 400, 400, 165f, stripBottomRightWatermark: true);
    }

    // 2. Quý tộc cơ khí 2 (Gemini_Generated_Image_h2crymh2crymh2cr.png - Top Gatekeeper)
    private static void ExtractNoble2()
    {
        const string src = "Assets/Art/Characters/Enemies/RichDistrict/Source/Normal/Gemini_Generated_Image_h2crymh2crymh2cr.png";
        var frames = new List<FrameRect>
        {
            new FrameRect("idle_0", 13, 218, 2092, 2313),
            new FrameRect("idle_1", 243, 449, 2092, 2313),
            new FrameRect("idle_2", 469, 573, 2092, 2313),

            new FrameRect("walk_0", 1100, 1196, 2092, 2313),
            new FrameRect("walk_1", 1260, 1368, 2092, 2313),
            new FrameRect("walk_2", 1429, 1540, 2092, 2313),
            new FrameRect("walk_3", 1590, 1724, 2092, 2313),

            new FrameRect("attack_0", 9, 306, 1802, 2012),
            new FrameRect("attack_1", 309, 650, 1802, 2012),
            new FrameRect("attack_2", 667, 970, 1802, 2012),
            new FrameRect("attack_3", 984, 1264, 1802, 2012),
            new FrameRect("attack_4", 1294, 1502, 1802, 2012),
            new FrameRect("attack_5", 1520, 1785, 1802, 2012),

            new FrameRect("hurt_0", 30, 212, 1577, 1752),
            new FrameRect("hurt_1", 237, 403, 1577, 1752),
            new FrameRect("hurt_2", 451, 604, 1577, 1752),
            new FrameRect("hurt_3", 652, 790, 1577, 1752),

            new FrameRect("dead_0", 958, 1247, 1577, 1752),
            new FrameRect("dead_1", 1257, 1524, 1577, 1752),
            new FrameRect("dead_2", 1550, 1775, 1577, 1752)
        };

        BuildSheet(src, OutDir + "Noble2_Sheet.png", frames, 5, 4, 360, 260, 105f);
    }

    // 3. Kẻ hầu cận điên cuồng (Gemini_Generated_Image_h2crymh2crymh2cr.png - Bottom Crazed Servant)
    private static void ExtractCrazedServant()
    {
        const string src = "Assets/Art/Characters/Enemies/RichDistrict/Source/Normal/Gemini_Generated_Image_h2crymh2crymh2cr.png";
        var frames = new List<FrameRect>
        {
            new FrameRect("idle_0", 10, 154, 400, 575),

            new FrameRect("walk_0", 305, 450, 400, 575),
            new FrameRect("walk_1", 498, 627, 400, 575),
            new FrameRect("walk_2", 664, 783, 400, 575),

            // 3-hit combo attack sequence: wind-up + claw/wrench slashes
            new FrameRect("attack_0", 1393, 1532, 400, 575),
            new FrameRect("attack_1", 1560, 1669, 400, 575),
            new FrameRect("attack_2", 248, 474, 193, 368),
            new FrameRect("attack_3", 693, 934, 193, 368),
            new FrameRect("attack_4", 935, 1142, 193, 368),
            new FrameRect("attack_5", 1156, 1350, 193, 368),
            new FrameRect("attack_6", 1378, 1515, 193, 368),
            new FrameRect("attack_7", 1564, 1707, 193, 368),

            new FrameRect("hurt_0", 59, 227, 15, 148),

            new FrameRect("dead_0", 327, 517, 15, 148),
            new FrameRect("dead_1", 567, 760, 15, 148),
            new FrameRect("dead_2", 810, 1002, 15, 148),
            new FrameRect("dead_3", 1047, 1246, 15, 148),
            new FrameRect("dead_4", 1297, 1528, 15, 148)
        };

        BuildSheet(src, OutDir + "CrazedServant_Sheet.png", frames, 6, 3, 280, 240, 95f);
    }

    // 4. Quái Elite: Quý tộc đồ tể (quaielite.png.png)
    private static void ExtractButcherElite()
    {
        const string src = "Assets/Art/Characters/Enemies/RichDistrict/Source/Elite/quaielite.png.png";
        var frames = new List<FrameRect>
        {
            new FrameRect("idle_0", 111, 421, 1911, 2252),

            new FrameRect("walk_0", 108, 418, 1466, 1834),
            new FrameRect("walk_1", 536, 843, 1466, 1834),
            new FrameRect("walk_2", 937, 1238, 1466, 1834),
            new FrameRect("walk_3", 1295, 1645, 1466, 1834),

            new FrameRect("attack_0", 57, 342, 916, 1365),
            new FrameRect("attack_1", 380, 665, 916, 1365),
            new FrameRect("attack_2", 722, 1104, 916, 1365),
            new FrameRect("attack_3", 1105, 1419, 916, 1365),
            new FrameRect("attack_4", 1441, 1766, 916, 1365),

            new FrameRect("hurt_0", 81, 404, 465, 806),
            new FrameRect("hurt_1", 501, 851, 465, 806),
            new FrameRect("hurt_2", 914, 1283, 465, 806),
            new FrameRect("hurt_3", 1366, 1672, 465, 806),

            new FrameRect("dead_0", 42, 410, 22, 374),
            new FrameRect("dead_1", 428, 719, 22, 374),
            new FrameRect("dead_2", 745, 1082, 22, 374),
            new FrameRect("dead_3", 1083, 1434, 22, 374),
            new FrameRect("dead_4", 1452, 1770, 22, 374)
        };

        BuildSheet(src, OutDir + "ButcherElite_Sheet.png", frames, 5, 4, 420, 460, 118f, stripBottomRightWatermark: true);
    }

    // 5. Boss: Đức ông quý tộc (xoanencanva.png - Phase 1 & Phase 2)
    private static void ExtractBossBaron()
    {
        const string src = "Assets/Art/Characters/Enemies/RichDistrict/Source/Boss/xoanencanva.png";
        var frames = new List<FrameRect>
        {
            // Phase 1
            new FrameRect("p1_idle_0", 47, 218, 2103, 2284),

            new FrameRect("p1_walk_0", 31, 179, 1877, 2045),
            new FrameRect("p1_walk_1", 227, 373, 1877, 2045),
            new FrameRect("p1_walk_2", 418, 581, 1877, 2045),
            new FrameRect("p1_walk_3", 622, 768, 1877, 2045),
            new FrameRect("p1_walk_4", 812, 969, 1877, 2045),
            new FrameRect("p1_walk_5", 1010, 1156, 1877, 2045),

            new FrameRect("p1_attack_0", 29, 240, 1662, 1833),
            new FrameRect("p1_attack_1", 246, 471, 1662, 1833),
            new FrameRect("p1_attack_2", 473, 676, 1662, 1833),
            new FrameRect("p1_attack_3", 692, 846, 1662, 1833),
            new FrameRect("p1_attack_4", 857, 1043, 1662, 1833),
            new FrameRect("p1_attack_5", 1054, 1256, 1662, 1833),

            new FrameRect("p1_skill_0", 29, 202, 1418, 1618),
            new FrameRect("p1_skill_1", 206, 349, 1418, 1618),
            new FrameRect("p1_skill_2", 352, 516, 1418, 1618),
            new FrameRect("p1_skill_3", 535, 671, 1418, 1618),
            new FrameRect("p1_skill_4", 688, 901, 1418, 1618),
            new FrameRect("p1_skill_5", 916, 1152, 1418, 1618),
            new FrameRect("p1_skill_6", 1176, 1327, 1418, 1618),
            new FrameRect("p1_skill_7", 1361, 1576, 1418, 1618),
            new FrameRect("p1_skill_8", 1599, 1763, 1418, 1618),

            new FrameRect("p1_hurt_0", 30, 209, 1211, 1369),
            new FrameRect("p1_hurt_1", 246, 438, 1211, 1369),
            new FrameRect("p1_hurt_2", 470, 622, 1211, 1369),
            new FrameRect("p1_hurt_3", 673, 824, 1211, 1369),

            // Phase 2 Transition + Idle
            new FrameRect("p2_trans_0", 39, 227, 902, 1093),
            new FrameRect("p2_trans_1", 255, 428, 902, 1093),
            new FrameRect("p2_trans_2", 467, 649, 902, 1093),
            new FrameRect("p2_trans_3", 687, 876, 902, 1093),
            new FrameRect("p2_trans_4", 914, 1105, 902, 1093),
            new FrameRect("p2_trans_5", 1147, 1336, 902, 1093),

            new FrameRect("p2_idle_0", 1446, 1720, 902, 1093),

            // Phase 2 Dual-blade Attack (6 frames)
            new FrameRect("p2_attack_0", 32, 265, 670, 848),
            new FrameRect("p2_attack_1", 276, 446, 670, 848),
            new FrameRect("p2_attack_2", 471, 664, 670, 848),
            new FrameRect("p2_attack_3", 689, 897, 670, 848),
            new FrameRect("p2_attack_4", 916, 1126, 670, 848),
            new FrameRect("p2_attack_5", 1140, 1360, 670, 848),

            // Phase 2 Skills: 0-2 sword plunge fire pillars, 3-5 spinning gears, 6-7 gear laser
            new FrameRect("p2_skill_0", 28, 193, 437, 622),
            new FrameRect("p2_skill_1", 204, 371, 437, 622),
            new FrameRect("p2_skill_2", 380, 535, 437, 622),
            new FrameRect("p2_skill_3", 572, 737, 437, 622),
            new FrameRect("p2_skill_4", 762, 941, 437, 622),
            new FrameRect("p2_skill_5", 969, 1148, 437, 622),
            new FrameRect("p2_skill_6", 1169, 1347, 437, 622),
            new FrameRect("p2_skill_7", 1370, 1763, 437, 622),

            new FrameRect("p2_hurt_0", 35, 203, 221, 376),
            new FrameRect("p2_hurt_1", 245, 422, 221, 376),
            new FrameRect("p2_hurt_2", 458, 628, 221, 376),
            new FrameRect("p2_hurt_3", 669, 843, 221, 376),

            new FrameRect("dead_0", 35, 213, 13, 146),
            new FrameRect("dead_1", 236, 413, 13, 146),
            new FrameRect("dead_2", 439, 612, 13, 146),
            new FrameRect("dead_3", 631, 806, 13, 146),
            new FrameRect("dead_4", 825, 986, 13, 146),
            new FrameRect("dead_5", 1009, 1153, 13, 146),
            new FrameRect("dead_6", 1177, 1359, 13, 146),
            new FrameRect("dead_7", 1384, 1570, 13, 146),
            new FrameRect("dead_8", 1593, 1759, 13, 146)
        };

        BuildSheet(src, OutDir + "BossBaron_Sheet.png", frames, 8, 8, 410, 250, 72f);
    }

    private static void BuildSheet(
        string srcPath,
        string dstPath,
        List<FrameRect> frames,
        int cols,
        int rows,
        int cellW,
        int cellH,
        float ppu,
        bool stripBottomRightWatermark = false)
    {
        byte[] bytes = File.ReadAllBytes(Path.GetFullPath(srcPath));
        var srcTex = new Texture2D(2, 2, TextureFormat.RGBA32, false);
        ImageConversion.LoadImage(srcTex, bytes);
        Color32[] srcPixels = srcTex.GetPixels32();
        int srcW = srcTex.width;
        int srcH = srcTex.height;

        int sheetW = cols * cellW;
        int sheetH = rows * cellH;
        Color32[] outPixels = new Color32[sheetW * sheetH]; // default transparent (0,0,0,0)

        var spriteMetas = new List<SpriteMetaData>(frames.Count);

        for (int idx = 0; idx < frames.Count; idx++)
        {
            FrameRect f = frames[idx];
            int cropW = f.X1 - f.X0 + 1;
            int cropH = f.YTop - f.YBot + 1;
            Color32[] crop = new Color32[cropW * cropH];

            for (int cy = 0; cy < cropH; cy++)
            {
                int sy = f.YBot + cy;
                for (int cx = 0; cx < cropW; cx++)
                {
                    int sx = f.X0 + cx;
                    Color32 px = srcPixels[sy * srcW + sx];

                    // Optional Gemini corner diamond watermark cleanup
                    if (stripBottomRightWatermark && sx > srcW - 145 && sy < 145 &&
                        px.r > 160 && px.g > 160 && px.b > 160 &&
                        Mathf.Abs(px.r - px.g) < 18 && Mathf.Abs(px.g - px.b) < 18)
                    {
                        px = new Color32(255, 255, 255, 255);
                    }

                    crop[cy * cropW + cx] = px;
                }
            }

            RemoveWhiteBackgroundFloodFill(crop, cropW, cropH);
            RemoveTopTextComponents(crop, cropW, cropH, 48);

            // Compute tight non-transparent bounds after background removal
            int minX = cropW, maxX = -1, minY = cropH, maxY = -1;
            for (int cy = 0; cy < cropH; cy++)
            {
                for (int cx = 0; cx < cropW; cx++)
                {
                    if (crop[cy * cropW + cx].a > 10)
                    {
                        if (cx < minX) minX = cx;
                        if (cx > maxX) maxX = cx;
                        if (cy < minY) minY = cy;
                        if (cy > maxY) maxY = cy;
                    }
                }
            }

            int gridCol = idx % cols;
            int gridRow = rows - 1 - (idx / cols); // top-to-bottom row order
            int dstCellX = gridCol * cellW;
            int dstCellY = gridRow * cellH;

            if (maxX >= minX && maxY >= minY)
            {
                int contentW = maxX - minX + 1;
                int contentH = maxY - minY + 1;
                int offsetX = (cellW - contentW) / 2;
                int bottomPad = 8;
                int offsetY = f.AlignFeet ? bottomPad : (cellH - contentH) / 2;

                for (int dy = 0; dy < contentH && (offsetY + dy) < cellH; dy++)
                {
                    int cy = minY + dy;
                    for (int dx = 0; dx < contentW && (offsetX + dx) < cellW; dx++)
                    {
                        int cx = minX + dx;
                        Color32 c = crop[cy * cropW + cx];
                        if (c.a > 0)
                        {
                            int outX = dstCellX + offsetX + dx;
                            int outY = dstCellY + offsetY + dy;
                            outPixels[outY * sheetW + outX] = c;
                        }
                    }
                }
            }

            spriteMetas.Add(new SpriteMetaData
            {
                name = f.Name,
                rect = new Rect(dstCellX, dstCellY, cellW, cellH),
                alignment = (int)SpriteAlignment.Custom,
                pivot = new Vector2(0.5f, 0.5f)
            });
        }

        var outTex = new Texture2D(sheetW, sheetH, TextureFormat.RGBA32, false);
        outTex.SetPixels32(outPixels);
        outTex.Apply();

        File.WriteAllBytes(Path.GetFullPath(dstPath), outTex.EncodeToPNG());
        UnityEngine.Object.DestroyImmediate(srcTex);
        UnityEngine.Object.DestroyImmediate(outTex);

        AssetDatabase.ImportAsset(dstPath, ImportAssetOptions.ForceUpdate);
        var importer = AssetImporter.GetAtPath(dstPath) as TextureImporter;
        if (importer != null)
        {
            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Multiple;
            importer.spritePixelsPerUnit = ppu;
            importer.maxTextureSize = 4096;
            importer.filterMode = FilterMode.Point;
            importer.textureCompression = TextureImporterCompression.Uncompressed;
            importer.spritesheet = spriteMetas.ToArray();
            EditorUtility.SetDirty(importer);
            importer.SaveAndReimport();
        }
    }

    private static void RemoveWhiteBackgroundFloodFill(Color32[] pixels, int w, int h)
    {
        bool[] visited = new bool[w * h];
        var queue = new Queue<int>(w * 2 + h * 2);

        bool IsBackgroundColor(Color32 c)
        {
            if (c.a <= 20) return true;
            int min = Mathf.Min(c.r, Mathf.Min(c.g, c.b));
            int max = Mathf.Max(c.r, Mathf.Max(c.g, c.b));
            return min >= 228 && (max - min) <= 22;
        }

        void EnqueueIfBg(int x, int y)
        {
            int idx = y * w + x;
            if (!visited[idx] && IsBackgroundColor(pixels[idx]))
            {
                visited[idx] = true;
                queue.Enqueue(idx);
            }
        }

        for (int x = 0; x < w; x++)
        {
            EnqueueIfBg(x, 0);
            EnqueueIfBg(x, h - 1);
        }
        for (int y = 0; y < h; y++)
        {
            EnqueueIfBg(0, y);
            EnqueueIfBg(w - 1, y);
        }

        while (queue.Count > 0)
        {
            int idx = queue.Dequeue();
            pixels[idx] = new Color32(0, 0, 0, 0);

            int x = idx % w;
            int y = idx / w;
            if (x > 0) EnqueueIfBg(x - 1, y);
            if (x < w - 1) EnqueueIfBg(x + 1, y);
            if (y > 0) EnqueueIfBg(x, y - 1);
            if (y < h - 1) EnqueueIfBg(x, y + 1);
        }

        // Soft fringe cleanup: any remaining near-white pixel adjacent to transparent becomes semi-transparent or clear
        for (int y = 1; y < h - 1; y++)
        {
            for (int x = 1; x < w - 1; x++)
            {
                int idx = y * w + x;
                Color32 c = pixels[idx];
                if (c.a == 0) continue;

                int min = Mathf.Min(c.r, Mathf.Min(c.g, c.b));
                int max = Mathf.Max(c.r, Mathf.Max(c.g, c.b));
                if (min >= 220 && (max - min) <= 24)
                {
                    if (pixels[idx - 1].a == 0 || pixels[idx + 1].a == 0 ||
                        pixels[idx - w].a == 0 || pixels[idx + w].a == 0)
                    {
                        pixels[idx] = new Color32(0, 0, 0, 0);
                    }
                }
            }
        }
    }

    private static void RemoveTopTextComponents(Color32[] pixels, int w, int h, int topBandPx)
    {
        bool[] visited = new bool[w * h];
        var comp = new List<int>(256);
        var queue = new Queue<int>(256);
        int topThreshold = Mathf.Max(0, h - topBandPx);

        for (int y = topThreshold; y < h; y++)
        {
            for (int x = 0; x < w; x++)
            {
                int start = y * w + x;
                if (visited[start] || pixels[start].a <= 10) continue;

                comp.Clear();
                queue.Clear();
                visited[start] = true;
                queue.Enqueue(start);
                int minY = y, maxY = y;

                while (queue.Count > 0)
                {
                    int idx = queue.Dequeue();
                    comp.Add(idx);
                    int pxX = idx % w;
                    int pxY = idx / w;
                    if (pxY < minY) minY = pxY;
                    if (pxY > maxY) maxY = pxY;

                    for (int dy = -1; dy <= 1; dy++)
                    {
                        int ny = pxY + dy;
                        if (ny < 0 || ny >= h) continue;
                        for (int dx = -1; dx <= 1; dx++)
                        {
                            int nx = pxX + dx;
                            if (nx < 0 || nx >= w) continue;
                            int nIdx = ny * w + nx;
                            if (!visited[nIdx] && pixels[nIdx].a > 10)
                            {
                                visited[nIdx] = true;
                                queue.Enqueue(nIdx);
                            }
                        }
                    }
                }

                // Erase small disconnected glyph components located in the top label band
                if (comp.Count < 450 && minY >= topThreshold - 8)
                {
                    foreach (int idx in comp)
                        pixels[idx] = new Color32(0, 0, 0, 0);
                }
            }
        }
    }

    private static void CreateVfxSprites()
    {
        // 1. Gear Sprite (64x64 pixel-art golden/bronze clockwork gear)
        CreateProceduralSprite(OutDir + "VFX_Gear.png", 64, 64, 48f, (x, y, w, h) =>
        {
            float cx = (x - w * 0.5f);
            float cy = (y - h * 0.5f);
            float r = Mathf.Sqrt(cx * cx + cy * cy);
            float ang = Mathf.Atan2(cy, cx);
            float tooth = Mathf.Cos(ang * 8f) > 0.25f ? 28f : 22f;
            if (r > tooth || r < 7f) return new Color32(0, 0, 0, 0);
            if (r < 9f || r > tooth - 2f || (r > 13f && r < 16f))
                return new Color32(55, 35, 18, 255);
            if (r < 13f) return new Color32(215, 165, 65, 255);
            return new Color32(180, 125, 45, 255);
        });

        // 2. Shockwave / Energy Wave Sprite (64x64 crescent wave)
        CreateProceduralSprite(OutDir + "VFX_Wave.png", 64, 64, 32f, (x, y, w, h) =>
        {
            float nx = (x - w * 0.35f) / (w * 0.45f);
            float ny = (y - h * 0.5f) / (h * 0.46f);
            float d = nx * nx + ny * ny;
            if (nx < -0.2f || d > 1f) return new Color32(0, 0, 0, 0);
            float inner = (nx + 0.15f) * (nx + 0.15f) + ny * ny * 1.15f;
            if (inner < 0.55f) return new Color32(0, 0, 0, 0);
            byte a = (byte)(Mathf.Clamp01((1f - d) * 4f) * 255);
            return d > 0.72f ? new Color32(255, 175, 45, a) : new Color32(255, 240, 140, a);
        });

        // 3. Fire Pillar Sprite (48x128 vertical flame column)
        CreateProceduralSprite(OutDir + "VFX_FirePillar.png", 48, 128, 32f, (x, y, w, h) =>
        {
            float nx = Mathf.Abs(x - w * 0.5f) / (w * 0.45f);
            float ny = (float)y / h;
            float taper = 1f - ny * 0.45f;
            float edge = nx / taper;
            if (edge > 1f) return new Color32(0, 0, 0, 0);
            float flicker = Mathf.Sin(y * 0.35f) * 0.15f;
            if (edge + flicker > 0.92f) return new Color32(230, 80, 20, 220);
            if (edge < 0.45f) return new Color32(255, 245, 165, 245);
            return new Color32(255, 155, 35, 235);
        });

        // 4. Laser Beam Sprite (64x32 horizontal golden beam)
        CreateProceduralSprite(OutDir + "VFX_Laser.png", 64, 32, 32f, (x, y, w, h) =>
        {
            float ny = Mathf.Abs(y - h * 0.5f) / (h * 0.45f);
            if (ny > 1f) return new Color32(0, 0, 0, 0);
            if (ny < 0.35f) return new Color32(255, 250, 210, 255);
            if (ny < 0.75f) return new Color32(255, 195, 65, 230);
            return new Color32(255, 125, 20, 160);
        });

        // 5. Temporal Memory Fragment Sprite (48x48 glowing cyan-gold shard)
        CreateProceduralSprite(OutDir + "VFX_MemoryFragment.png", 48, 48, 32f, (x, y, w, h) =>
        {
            float dx = Mathf.Abs(x - w * 0.5f) / (w * 0.35f);
            float dy = Mathf.Abs(y - h * 0.5f) / (h * 0.45f);
            float diamond = dx + dy;
            if (diamond > 1f) return new Color32(0, 0, 0, 0);
            if (diamond > 0.75f) return new Color32(60, 220, 255, 255);
            if (diamond > 0.35f) return new Color32(150, 245, 255, 255);
            return new Color32(255, 245, 190, 255);
        });
    }

    private static void CreateProceduralSprite(string path, int w, int h, float ppu, Func<int, int, int, int, Color32> pixelFunc)
    {
        var tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
        Color32[] px = new Color32[w * h];
        for (int y = 0; y < h; y++)
            for (int x = 0; x < w; x++)
                px[y * w + x] = pixelFunc(x, y, w, h);
        tex.SetPixels32(px);
        tex.Apply();
        File.WriteAllBytes(Path.GetFullPath(path), tex.EncodeToPNG());
        UnityEngine.Object.DestroyImmediate(tex);

        AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceUpdate);
        var imp = AssetImporter.GetAtPath(path) as TextureImporter;
        if (imp != null)
        {
            imp.textureType = TextureImporterType.Sprite;
            imp.spriteImportMode = SpriteImportMode.Single;
            imp.spritePixelsPerUnit = ppu;
            imp.filterMode = FilterMode.Point;
            imp.textureCompression = TextureImporterCompression.Uncompressed;
            EditorUtility.SetDirty(imp);
            imp.SaveAndReimport();
        }
    }
}
#endif
