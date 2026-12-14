using UnityEngine;
using System.Diagnostics;  
using System;
namespace Projects.Benchmarks
{
    public readonly struct BenchmarkResult
    {
        public readonly string CaseName;
        public readonly double ElapsedMs;
        public readonly long AllocateBytes;

        public BenchmarkResult(string caseName, double elapsedMs, long allocateBytes)
        {
            this.CaseName = caseName;
            this.ElapsedMs = elapsedMs;
            this.AllocateBytes = allocateBytes;
        }   
    }
}
