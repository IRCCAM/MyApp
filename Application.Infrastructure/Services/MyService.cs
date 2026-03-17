using Application.Core.Interfaces.Services;

namespace Application.Infrastructure.Services
{
    public class MyService : IMyService
    {
        public Task<string> DoSomething()
        {
            return Task.FromResult("Infra funcionando");
        }
    }
}
