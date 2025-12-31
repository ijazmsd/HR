using HR.Core.Entities;
using HR.Core.Interface.Repositories;
using HR.Infrastructure.Data.Context;
using HR.Infrastructure.Data.Repositories.Base;
using HR.Shared.Enum;
using HR.Shared.Extentions;
using HR.Shared.Request.Feature;
using HR.Shared.Response.Feature;
using HR.Shared.Response.Shared;
using Microsoft.EntityFrameworkCore;

namespace HR.Infrastructure.Data.Repositories
{
    public class FeatureRepository : EFRepository<Features>, IFeatureRepository
    {

        private readonly HRDbContext _dbContext;

        public FeatureRepository(HRDbContext dbContext) : base(dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<PaginationResponse> GetAll(FeatureFilterRequest featureFilterRequest, int userId)
        {
            var query = _dbContext.Features/*Where(x => x.CreatedBy == userId && x.IsDeleted != true)*/
                        .Select(x => new FeatureResponse
                        {
                            Id = x.Id,
                            Name = x.Name,
                            IsCommon = x.IsCommon,
                            CreatedDate = x.CreatedDate,
                            SortOrder = x.SortOrder,
                            Status = x.Status
                        }).ToList();
            var totalRecords = query.Count();
            var totalPages = (int)Math.Ceiling(totalRecords / (double)(featureFilterRequest?.PageSize ?? 10));
            var paginatedData = query.Skip((featureFilterRequest?.PageNumber - 1 ?? 0) * (featureFilterRequest?.PageSize ?? 10)).Take(featureFilterRequest?.PageSize ?? 10);
            return new PaginationResponse
            {
                TotalCount = totalRecords,
                CurrentPage = featureFilterRequest?.PageNumber ?? 1,
                TotalPages = totalPages,
                PageSize = featureFilterRequest?.PageSize ?? 10,
                Data = paginatedData
            };
        }
        public async Task<Features> GetFeatureById(int Id)
        {
            return await _dbContext.Features.Where(x => x.Id == Id).FirstOrDefaultAsync();
        }
        public async Task<Features> GetFeatureForDropdDownList(int UserId)
        {
            return await _dbContext.Features
                .Where(x => x.CreatedBy == UserId)
                .Select(x => new Features
                {
                    Id = x.Id,
                    Name = x.Name
                })
                .FirstOrDefaultAsync();
        }

        public async Task<IReadOnlyList<Features>> ListApprovalFeatuesByModule(string Module, bool IsApprovals = false)
        {
            var features = await _dbContext.Features
                .Where(f => f.Module == Module && f.Status == (int)FeatureStatus.Active && f.IsDeleted == false)
                .OrderBy(f => f.SortOrder)
                .ToListAsync();

            features.ForEach(f => f.Roles = _dbContext.Roles
            .Select(r => new Role
            {
                IsChecked = IsApprovals ? _dbContext.FeaturesApprovalss.Any(fp => fp.FeautureId == f.Id && fp.RoleId == r.Id)
                        : _dbContext.FeaturesPermissions.Any(fp => fp.FeautureId == f.Id && fp.RoleId == r.Id),
                Id = r.Id,
                Name = r.Name,
                RoleStatus = r.RoleStatus
            }).Where(r => r.RoleStatus == (int)RoleStatus.Active)
            .AsEnumerable()
            .Where(r => IsApprovals ? r.Name.In("Standard", "Limited") : true)
            .ToList());

            return features;
        }
    }
}
