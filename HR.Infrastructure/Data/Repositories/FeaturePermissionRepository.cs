using HR.Core.Entities;
using HR.Core.Interface.Repositories;
using HR.Infrastructure.Data.Context;
using HR.Infrastructure.Data.Repositories.Base;
using HR.Shared.Enum;
using HR.Shared.Request.FeaturePermission;
using HR.Shared.Response.FeaturePermission;
using HR.Shared.Response.Shared;
using Microsoft.EntityFrameworkCore;

namespace HR.Infrastructure.Data.Repositories
{
    public class FeaturePermissionRepository : EFRepository<FeaturesPermissions>, IFeaturePermissionRepository
    {

        private readonly HRDbContext _dbContext;
        private readonly IRoleRepository _iroleRepository;
        private readonly IFeatureRepository _featureRepository;
        public FeaturePermissionRepository(HRDbContext dbContext,
            IRoleRepository iroleRepository,
            IFeatureRepository featureRepository) : base(dbContext)
        {
            _dbContext = dbContext;
            _iroleRepository = iroleRepository;
            _featureRepository = featureRepository;
        }

        //public async Task<PaginationResponse> GetAll(int userId, FeaturePermissionFilterRequest? featurePermissionFilterRequest)
        //{
        //    var roles = await _dbContext.Roles.ToListAsync();

        //    var query = from f in _dbContext.Features
        //                where !f.IsDeleted.HasValue || f.IsDeleted.Value == false
        //                select new
        //                {
        //                    Feature = f,
        //                    FeaturePermissions = _dbContext.FeaturesPermissions
        //                                            .Where(fp => fp.FeautureId == f.Id && fp.CreatedBy == userId && (!fp.IsDeleted.HasValue || fp.IsDeleted.Value == false))
        //                                            .Select(fp => new
        //                                            {
        //                                                fp.Id,
        //                                                fp.RoleId,
        //                                                fp.Status,
        //                                                fp.AssignmentDate
        //                                            })
        //                                            .ToList()
        //                };

        //    var result = await query.ToListAsync();

        //    var featurePermissionResponses = result.Select(f => new FeaturePermissionResponse
        //    {
        //        FeatureId = f.Feature.Id,
        //        Id = f.FeaturePermissions.FirstOrDefault()?.Id ?? 0,
        //        FeatureName = f.Feature.Name,
        //        RolePermissions = roles.ToDictionary(
        //            role => role.Name,
        //            role => new RolePermission
        //            {
        //                RoleId = role.Id,
        //                IsChecked = f.FeaturePermissions.Any(fp => fp.RoleId == role.Id)

        //            }
        //        ),

        //    }).ToList();

        //    // Pagination logic
        //    var totalRecords = featurePermissionResponses.Count();
        //    var totalPages = (int)Math.Ceiling(totalRecords / (double)(featurePermissionFilterRequest?.PageSize ?? 10));
        //    var paginatedData = featurePermissionResponses
        //        .Skip((featurePermissionFilterRequest?.PageNumber - 1 ?? 0) * (featurePermissionFilterRequest?.PageSize ?? 10))
        //        .Take(featurePermissionFilterRequest?.PageSize ?? 10)
        //        .ToList();

        //    return new PaginationResponse
        //    {
        //        TotalCount = totalRecords,
        //        CurrentPage = featurePermissionFilterRequest?.PageNumber ?? 1,
        //        TotalPages = totalPages,
        //        PageSize = featurePermissionFilterRequest?.PageSize ?? 10,
        //        Data = paginatedData
        //    };
        //}

        public async Task<FeaturesPermissions> GetPermissionById(int Id)
        {
            return await _dbContext.FeaturesPermissions.Where(x => x.Id == Id).FirstOrDefaultAsync();
        }
        public async Task<int> DeletePermissionsByModule(string Module)
        {
            var featureIdsToDelete = _dbContext.Features.Where(f => f.Module == Module).Select(f => f.Id).ToList();
            var permissionsToDelete = _dbContext.FeaturesPermissions.Where(p => featureIdsToDelete.Contains(p.FeautureId.Value)).ToList();
            _dbContext.FeaturesPermissions.RemoveRange(permissionsToDelete);
            return await _dbContext.SaveChangesAsync();
        }
        public async Task<FeaturePermissionResponse> GetPermissionsByModule(string Module)
        {
            var roles = await _iroleRepository.ListAllAsync();
            var features = await _featureRepository.ListApprovalFeatuesByModule(Module);

            var activeRoles = roles.Where(r => r.RoleStatus == (int)RoleStatus.Active)
                                   .Select(r => new RolePermission
                                   {
                                       RoleId = r.Id,
                                       Name = r.Name,
                                       IsChecked = r.IsChecked
                                   })
                                   .ToList();

            var model = new FeaturePermissionResponse()
            {
                Module = Module,
                Features = features.Select(f => new FeaturesPermission
                {
                    FeatureId = f.Id,
                    Name = f.Name,
                    Module = f.Module,
                    IsCommon = f.IsCommon,
                    SortOrder = f.SortOrder,
                    Status = f.Status,
                    Roles = activeRoles
                }).ToList(),
            };

            return model;
        }
    }
}
