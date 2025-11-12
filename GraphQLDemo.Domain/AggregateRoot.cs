using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GraphQLDemo.Domain
{
    public abstract class AggregateRoot : Entity
    {
        public string CreatedBy { get; set; } = "system";
    }
}
