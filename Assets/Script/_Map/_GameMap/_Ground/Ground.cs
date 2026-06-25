using System.Threading.Tasks;
using LrwLib.ButtonAttribute;
using UnityEngine;

namespace Script._Map._GameMap._Ground
{
    [RequireComponent(typeof(Terrain))]
    public class Ground : MonoBehaviour
    {
        [Space]
        [Header("값 관련")]
        //노이즈의 스케일 값이 클수록 새밀한 노이즈가 표현된다
        [SerializeField] private float mapScale = 0.003f;
        //맵의 사이즈
        [SerializeField] private int mapSize = 4096;
        //맵의 최대높이
        [SerializeField] private int depth = 600;
        
        //랜덤 생성을위한 시드
        private float _seed;
        private Terrain _terrain;
        
        private void Awake()
        {
            _ = CreateGround();
        }
        
        [Button]
        private async Task CreateGround()
        {
            _seed = Random.Range(0, 10000f);
            
            _terrain = GetComponent<Terrain>();
            
            var noiseArr = await Task.Run(GenerateNoise);

            SetTerrain(noiseArr);
        }
        
        private void SetTerrain(float[,] noiseArr)
        {

            //크기를 설정
            _terrain.terrainData.heightmapResolution = mapSize;
            _terrain.terrainData.size = new Vector3(mapSize, depth, mapSize);
            
            //지형 그리기
            _terrain.terrainData.SetHeights(0, 0, noiseArr);

        }

        //노이즈 생성 함수
        private float[,] GenerateNoise()
        {

            float[,] noiseArr = new float[mapSize, mapSize];

            for (int x = 0; x < mapSize; x++)
            {
                for (int y = 0; y < mapSize; y++)
                {
                    //랜덤한 노이즈를 생성
                    noiseArr[x, y] = Mathf.PerlinNoise(
                        x * mapScale + _seed,
                        y * mapScale + _seed);
                }

            }

            return noiseArr;

        }
    }
}