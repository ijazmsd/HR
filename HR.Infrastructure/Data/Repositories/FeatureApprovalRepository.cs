using HR.Core.Entities;
using HR.Core.Interface.Repositories;
using HR.Infrastructure.Data.Context;
using HR.Infrastructure.Data.Repositories.Base;
using HR.Shared.Request.FeatureApproval;
using HR.Shared.Response.FeatureApproval;
using HR.Shared.Response.Shared;
using Microsoft.EntityFrameworkCore;

namespace HR.Infrastructure.Data.Repositories
{
    public class FeatureApprovalRepository : EFRepository<FeaturesApprovals>, IFeatureApprovalRepository
    {

        private readonly HRDbContext _dbContext;

        public FeatureApprovalRepository(HRDbContext dbContext) : base(dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<PaginationResponse> GetAll(int userId, FeatureApprovalFilterRequest? featureApprovalFilterRequest)
        {
            var query = from fa in _dbContext.FeaturesApprovalss
                        join f in _dbContext.Features on fa.FeautureId equals f.Id
                        join r in _dbContext.Roles on fa.RoleId equals r.Id into fr
                        from r in fr.DefaultIfEmpty()
                        join u in _dbContext.Users on fa.RequestedBy equals u.Id into fu
                        from u in fu.DefaultIfEmpty()
                        where (fa.CreatedBy == userId && fa.IsDeleted != true) && (string.IsNullOrEmpty(featureApprovalFilterRequest.Search))
                        select new FeatureApprovalResponse
                        {
                            Id = fa.Id,
                            FeatureName = f.Name,
                            RoleName = r.Name,
                            Status = fa.Status,
                            AssignmentDate = fa.AssignmentDate,
                            RequestedByName = u.Username,
                            RequestedDate = fa.RequestedDate,
                            Description = fa.Description,
                            InitiallyChangedBy = fa.InitiallyChangedBy,
                            ChangeByName = u.Username,
                            ChangeDate = fa.ChangeDate,
                            EntityType = fa.EntityType
                        };
            var totalRecords = await query.CountAsync();
            var totalPages = (int)Math.Ceiling(totalRecords / (double)(featureApprovalFilterRequest?.PageSize ?? 10));
            var paginatedData = await query.Skip((featureApprovalFilterRequest?.PageNumber - 1 ?? 0) * (featureApprovalFilterRequest?.PageSize ?? 10)).Take(featureApprovalFilterRequest?.PageSize ?? 10).ToListAsync();
            return new PaginationResponse
            {
                TotalCount = totalRecords,
                CurrentPage = featureApprovalFilterRequest?.PageNumber ?? 1,
                TotalPages = totalPages,
                PageSize = featureApprovalFilterRequest?.PageSize ?? 10,
                Data = paginatedData
            };
        }

        public async Task<FeaturesApprovals> GetApprovalById(int Id)
        {
            return await _dbContext.FeaturesApprovalss.Where(x => x.Id == Id).FirstOrDefaultAsync();
        }
        public async Task<int> DeleteApprovalsByModule(string Module)
        {
            var featureIdsToDelete = _dbContext.Features.Where(f => f.Module == Module).Select(f => f.Id).ToList();
            var permissionsToDelete = _dbContext.FeaturesApprovalss.Where(p => featureIdsToDelete.Contains(p.FeautureId.Value)).ToList();
            _dbContext.FeaturesApprovalss.RemoveRange(permissionsToDelete);
            return await _dbContext.SaveChangesAsync();
        }
    }
}
