using UnityEngine;
using System;

namespace Projects.Benchmarks
{
    public class StructVsClassBenchmark : IBenchmarkCase
    {            
        private struct DataStruct {public float x, y, z;}
        private class DataClass {public float x, y , z;}    

        private readonly bool _useClass = true;
        private DataStruct[] _structData; //list of struct instances
        private DataClass[] _classData; //list of class instances   
        
        public StructVsClassBenchmark(bool useClass) {_useClass = useClass;}
        public string Name => _useClass ? "Class" : "Struct";
        public void Setup(int iterations)
        {
            if (_useClass)
            {
                _classData = new DataClass[iterations];
            }
            else
            {
                _structData = new DataStruct[iterations];
            }
        }

        public void Run(int iterations)
        {   
            if (_useClass)
            {
                for (int i = 0; i < iterations; i++)
                {
                    _classData[i] = new DataClass { x = i, y = i, z = i};
                }
            }
            else
            {
                for (int i = 0; i < iterations; i++)
                {
                    _structData[i] = new DataStruct { x = i, y = i, z = i}; 
                }
            }
        }
    }
}
