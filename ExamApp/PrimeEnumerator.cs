using System.Collections;
using System.Collections.Generic;

namespace ExamApp;

public class PrimeEnumerator : IEnumerator<int>
{
    private readonly int _count;
    private int _foundCount = 0;
    private int _currentNumber = 1;

    public PrimeEnumerator(int count)
    {
        _count = count;
    }

    public int Current { get; private set; }

    object IEnumerator.Current => Current;

    public bool MoveNext()
    {
        while (_foundCount < _count)
        {
            _currentNumber++;

            if (IsPrime(_currentNumber))
            {
                Current = _currentNumber;
                _foundCount++;
                return true;
            }
        }

        return false;
    }

    public void Reset()
    {
        _foundCount = 0;
        _currentNumber = 1;
        Current = 0;
    }

    public void Dispose()
    {
    }

    private bool IsPrime(int number)
    {
        if (number < 2)
        {
            return false;
        }

        for (int i = 2; i <= Math.Sqrt(number); i++)
        {
            if (number % i == 0)
            {
                return false;
            }
        }

        return true;
    }
}
