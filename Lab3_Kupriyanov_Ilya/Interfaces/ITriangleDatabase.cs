using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab3_Kupriyanov_Ilya.Interfaces
{
    public interface ITriangleDatabase
    {
        bool TryGetRecord(float a, float b, float c, out TriangleRecord record);
        void AddRecord(TriangleRecord record);
        void DeleteRecord(float a, float b, float c);
    }
}
