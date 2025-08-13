using Google.Protobuf.Reflection;
using Mysqlx.Crud;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C969Proj.Interfaces
{
    public interface IDBFunctions<T>
    {
        void AddEntity();

        void DeleteEntity();


        void UpdateEntity();

        void FindEntity();

        List<T> GetEntity();

    }
}
