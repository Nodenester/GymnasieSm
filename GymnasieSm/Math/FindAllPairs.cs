using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using GymnasieSm.Data;

namespace GymnasieSm.Math
{
    internal class FindAllPairs
    {
        public async Task<List<Pair>> CreateAllPairs(List<float> Lines)
        {
            List<Pair> pairs = new List<Pair>();
            foreach (var x in Lines)
            {
                foreach (var y in Lines)
                {
                    if (x != y || x > y)
                    {
                        if (Lines.Contains(x-y))
                        {
                            Pair NewPair = new Pair();
                            NewPair.Part1.Add(x);
                            NewPair.Part2.Add(y);
                            NewPair.Part2.Add(x-y);
                            NewPair.Amount = 3;
                            pairs.Add(NewPair);
                        }
                        else
                        {

                        }
                    }
                }
            }
        }
            
    }
}
