using System;
using Backend1.Models;

namespace Backend1.Services;

public class RandomCalcService : ICalcService
{
    private readonly Random _rand = new Random();

    public CalcResult GetRandomCalc()
    {
        int first = _rand.Next(0, 11);
        int second = _rand.Next(0, 11);

        return new CalcResult
        {
            First = first,
            Second = second
        };
    }
}

