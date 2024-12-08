using SeamLessTodoAPI.Migrations;
using SeamLessTodoAPI.Model;
using SeamLessTodoAPI.Services;

namespace SeamLessTodoAPI
{
    public class AppStartUpTask
    {
        private readonly IExternalService _externalService;
        private readonly AppDbContext _context;
        private readonly IRepository<ExternalTodo> _toDoRepository;

        public AppStartUpTask(IExternalService externalService, AppDbContext context, IRepository<ExternalTodo> toDoRepository)
        {
            _externalService = externalService;
            _context = context;
            _toDoRepository = toDoRepository;
        }

        public async Task RunAsync()
        {
            // Fetch the To-Do list from the external API
            await _externalService.FetchToDoListAsync();
           
        }
    }

}
