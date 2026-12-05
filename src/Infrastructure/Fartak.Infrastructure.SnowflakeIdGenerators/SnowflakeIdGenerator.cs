using Fartak.Application.Contract;
using IdGen;

namespace Fartak.Infrastructure.SnowflakeIdGenerators
{
    public class SnowflakeIdGenerator(IdGenerator generator)
     : Application.Contract.IIdGenerator<long>
    {
        public long GetId() => generator.CreateId();
    }
}
