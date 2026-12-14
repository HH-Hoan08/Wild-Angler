using UnityEngine;
using System;
using System.Diagnostics;
namespace Projects.Benchmarks
{
    public class BenchmarkRunner : MonoBehaviour
    {
        [SerializeField] private int _iterations = 1000;

        public event Action<BenchmarkResult> OnBenchmarkComplete;

        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {
        IBenchmarkCase [] cases =
            {
                new BoxingVsGenericBenchmark(false),
                new BoxingVsGenericBenchmark(true),
                new StructVsClassBenchmark(false),
                new StructVsClassBenchmark(true),
                new ListVsDictionaryBenchmark(true),
                new ListVsDictionaryBenchmark(false)
            };
            foreach (IBenchmarkCase testCase in cases){
                testCase.Setup(_iterations);
                GC.Collect();

                long memBefore = GC.GetTotalMemory(true);
                Stopwatch stopwatch = Stopwatch.StartNew();  

                testCase.Run(_iterations);

                stopwatch.Stop();
                long memAfter = GC.GetTotalMemory(false);

                var result = new BenchmarkResult(
                testCase.Name,
                stopwatch.Elapsed.TotalMilliseconds,
                Math.Max(0, memAfter - memBefore)
                );  
                
                OnBenchmarkComplete?.Invoke(result);
            }
        }

        // Update is called once per frame
        void Update()
        {
            
        }
    }
}
