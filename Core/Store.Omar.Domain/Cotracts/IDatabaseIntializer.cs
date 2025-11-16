using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Store.Omar.Domain.Cotracts
{
    public interface IDbIntializer
    {
        Task IntializeAsync();

    }
}
