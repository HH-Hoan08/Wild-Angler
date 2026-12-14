using UnityEngine;
using System.Diagnostics;  
using System;
namespace Projects.Benchmarks
{
    public interface IBenchmarkCase
    {
        string Name { get; }
        void Setup(int count);
        void Run(int iterations);
    }
}   
