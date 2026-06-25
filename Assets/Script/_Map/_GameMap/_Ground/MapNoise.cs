using UnityEngine;
using Random = UnityEngine.Random;

namespace Script._Map._GameMap._Ground
{
    public static class MapNoise
    {
        public static float[,] GetPerlinNoise(int[] seeds,int size, float mapScale = 1)
        {
            int count = seeds.Length;
            float[,] noise = new float[size, size];

            for (int i = 0; i < count; i++)
            {
                int seed = seeds[i];
                for (int x = 0; x < size; x++)
                {
                    for (int y = 0; y < size; y++)
                    {
                        noise[x, y] += Mathf.PerlinNoise(
                            x * mapScale + seed,
                            y * mapScale + seed) / count;
                    }
                }
            }
            
            return noise;
        }
    }
}