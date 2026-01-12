using SEIIICodeTest.API.Infrastructure.Context;

namespace SEIIICodeTest.API.Infrastructure.Seeding.Contracts
{
    public interface ISeeder
    {
        void Seed(AppContextInMemory context);

    }
}
