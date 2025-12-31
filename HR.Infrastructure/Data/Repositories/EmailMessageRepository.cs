using HR.Core.Entities;
using HR.Core.Interface.Repositories;
using HR.Infrastructure.Data.Context;
using HR.Infrastructure.Data.Repositories.Base;
using Microsoft.EntityFrameworkCore;

namespace HR.Infrastructure.Data.Repositories
{
    public class EmailMessageRepository: EFRepository<EmailMessage>, IEmailMessageRepository
    {
        private readonly HRDbContext _dbContext;

        public EmailMessageRepository(HRDbContext dbContext) : base(dbContext)
        {
            _dbContext = dbContext;
        }



        public async Task<EmailMessage> GetByType(int Type)
        {
            return await _dbContext.EmailMessages.Where(e => e.EmailType == Type).FirstOrDefaultAsync();
        }

    }
}
