using System.Collections.Generic;
using UnityEngine;
namespace Projects.Benchmarks
{
    public class ListVsDictionaryBenchmark : IBenchmarkCase
    {
        private bool _isList = true;
        private List<string> _list;
        private Dictionary<string, float> _dictionary;
        public string Name => _isList ? "List" : "Dictionary";
        public ListVsDictionaryBenchmark(bool isList)
        {
            _isList = isList;
        }
        
        public  void Setup(int iterations){
            if(_isList)
            {
                _list = new List<string>();
            }
            else
            {
                _dictionary = new Dictionary<string, float>();
            }
        }
        public void Run(int iterations)
        {
            if(_isList)
            {
                for(int i = 0; i < iterations; i++)
                {
                    _list.Add($"Item {i}");
                }
            }
            else
            {
                for(int i = 0; i < iterations; i++)
                {
                    _dictionary[$"Key {i}"] = i;
                }
            }
        }
    }
}

