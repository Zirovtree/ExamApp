using System.Collections;
using System.Collections.Generic;

namespace ExamApp;

public class PrimeSequence : IEnumerable<int>
{
    private readonly int _count;

    public PrimeSequence(int count)
    {
        _count = count;
    }

    public IEnumerator<int> GetEnumerator()
    {
        return new PrimeEnumerator(_count);
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }
}
