using UnityEngine;

namespace Projects.Benchmarks
{
    public class BenchmarkLogger : MonoBehaviour
    {
        [SerializeField] private BenchmarkRunner _runner;

        private void OnEnable()
        {
            if (_runner != null)
                _runner.OnBenchmarkComplete += HandleResult;
        }

        private void OnDisable()
        {
            if (_runner != null)
                _runner.OnBenchmarkComplete -= HandleResult;
        }

        private void HandleResult(BenchmarkResult result)
        {
            Debug.Log(
                $"[{result.CaseName}] Time: {result.ElapsedMs:F3} ms | Alloc: {result.AllocateBytes / 1024f:F2} KB"
            );
        }
    }
}