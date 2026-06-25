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
        [SerializeField] private int noiseCount = 5;
        //랜덤 생성을위한 시드
        private float _seed;
        private Terrain _terrain;
        
        private void Awake()
        {
            CreateGround();
        }
        
        [Button]
        private async void CreateGround()
        {
            _seed = Random.Range(0, 10000f);
            
            _terrain = GetComponent<Terrain>();
            
            int[] seeds = new int[noiseCount];
            for (int i = 0; i < noiseCount; i++) seeds[i] = Random.Range(0, 10000);
            
            var noiseArr = await Task.Run(() => MapNoise.GetPerlinNoise(seeds,mapSize,mapScale));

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
        
    }
}