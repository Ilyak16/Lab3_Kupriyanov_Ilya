using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab3_Kupriyanov_Ilya.Interfaces
{
    public interface IUserInputProvider
    {
        (string A, string B, string C) GetSides();
    }
}

