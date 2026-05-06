using Lab3_Kupriyanov_Ilya.Interfaces;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab3_Kupriyanov_Ilya.Services
{
    public class InMemoryDatabase : ITriangleDatabase
    {
        // Ключ формируется строкой для корректного сравнения float
        private readonly ConcurrentDictionary<string, TriangleRecord> _store = new();

        private static string MakeKey(float a, float b, float c) =>
            $"{a.ToString("G9", CultureInfo.InvariantCulture)},{b.ToString("G9", CultureInfo.InvariantCulture)},{c.ToString("G9", CultureInfo.InvariantCulture)}";

        public bool TryGetRecord(float a, float b, float c, out TriangleRecord record)
        {
            return _store.TryGetValue(MakeKey(a, b, c), out record);
        }

        public void AddRecord(TriangleRecord record)
        {
            _store[MakeKey(record.A, record.B, record.C)] = record;
        }

        public void DeleteRecord(float a, float b, float c)
        {
            _store.TryRemove(MakeKey(a, b, c), out _);
        }
    }
}
