using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Projects.Benchmarks
{
    public class BoxingVsGenericBenchmark : IBenchmarkCase
    {
        
        private ArrayList arrayList = new ArrayList(); //(List)Boxing in ArrayList(not use Generic)
        
        private List<int> genericList = new List<int>(); //List use Generic

        private bool _isGeneric = true;
        public BoxingVsGenericBenchmark(bool isGeneric)
        {
            _isGeneric = isGeneric;
        }

        public string Name => _isGeneric ? "Generic" : "Boxing";
        public void Setup(int iterations)
        {
            if(_isGeneric)
            {
                genericList = new List<int>(iterations);
            }
            else
            {
                arrayList = new ArrayList(iterations);
            }
        }       
        public void Run(int iterations)
        {
            if(_isGeneric)
            {
                for (int i = 0; i < iterations; i++)
                {
                    genericList.Add(i);
                }
            }
            else
            {
                for (int i = 0; i < iterations; i++)
                {
                    arrayList.Add(i);
                }
            }
        }
    }
}
