using AutoMapper;
using HR.API.Controllers.Base;
using HR.Core.Entities;
using HR.Core.Interface.Repositories;
using HR.Shared.Enum;
using HR.Shared.Extentions;
using HR.Shared.Request.Feature;
using HR.Shared.Request.FeatureApproval;
using HR.Shared.Request.FeaturePermission;
using HR.Shared.Response.Shared;
using Microsoft.AspNetCore.Mvc;

namespace HR.API.Controllers
{
    public class FeatureController : ApiBaseController
    {

        private readonly IFeatureRepository _featureRepository;
        private readonly IMapper _mapper;
        private readonly IFeaturePermissionRepository _featurePermissionRepository;
        private readonly IFeatureApprovalRepository _featureApprovalRepository;

        public FeatureController(
            IFeatureRepository featureRepository,
            IMapper mapper,
            IFeaturePermissionRepository featurePermissionRepository,
            IFeatureApprovalRepository featureApprovalRepository
            )
        {
            _featureRepository = featureRepository;
            _mapper = mapper;
            _featurePermissionRepository = featurePermissionRepository;
            _featureApprovalRepository = featureApprovalRepository;
        }

        [HttpPost("Save")]
        public async Task<IActionResult> Save([FromBody] FeatureRequest featureRequest)
        {
            try
            {
                Features feature;
                feature = _mapper.Map<Features>(featureRequest);
                if (feature.Id > 0)
                {
                    feature = await _featureRepository.GetByIdAsync(featureRequest.Id);
                    feature.Name = featureRequest.Name;
                    feature.Module = featureRequest.Module;
                    feature.IsCommon = featureRequest.IsCommon;
                    feature.SortOrder = featureRequest.SortOrder;
                    feature.Status = featureRequest.Status;
                    await _featureRepository.UpdateAsync(feature);
                }
                else
                {
                    feature.CreatedBy = UserId;
                    feature.IsDeleted = false;
                    feature.CreatedDate = DateTime.Now.ToTimeZoneTime("Arab Standard Time");
                    await _featureRepository.AddAsync(feature);
                }
                return Ok(new SharedResponse(true, 200, "Success", null));
            }
            catch (Exception ex)
            {
                return Ok(new SharedResponse(false, 400, ex.Message, null));
            }
        }

        [HttpPost("SavePermission")]
        public async Task<IActionResult> SavePermission(FeaturePermissionRequest Permissions)
        {
            try
            {
                await _featurePermissionRepository.DeletePermissionsByModule(Permissions.Module);

                var featureswithRoles = Permissions.Features.Where(f => f.Roles.Any(r => r.IsChecked));
                foreach (var feature in featureswithRoles)
                {
                    var assignedRoles = feature.Roles.Where(r => r.IsChecked);
                    foreach (var role in assignedRoles)
                    {
                        await _featurePermissionRepository.AddAsync(new FeaturesPermissions()
                        {
                            FeautureId = feature.FeatureId,
                            RoleId = role.RoleId,
                            AssignmentDate = DateTime.Now,
                            IsDeleted = false,
                            Status = (int)FeaturesPermissionStatus.Active
                        });
                    }
                }
                return Ok(new SharedResponse(true, 200, "Success", null));
            }
            catch (Exception ex)
            {
                return Ok(new SharedResponse(false, 400, ex.Message, null));
            }
        }

        [HttpPost("SaveApproval")]
        public async Task<IActionResult> SaveApproval([FromBody] FeatureApprovalRequest approvals)
        {
            try
            {
                FeaturesApprovals featuresApprovals = new FeaturesApprovals();
                featuresApprovals.RoleId = approvals.RoleId;
                featuresApprovals.FeautureId = approvals.FeautureId;
                featuresApprovals.Description = approvals.Description;
                featuresApprovals.AssignmentDate = DateTime.Now;
                featuresApprovals.CreatedBy = UserId;
                await _featureApprovalRepository.AddAsync(featuresApprovals);
                return Ok(new SharedResponse(true, 200, "Success", null));
            }
            catch (Exception ex)
            {
                return Ok(new SharedResponse(false, 400, ex.Message, null));
            }
        }

        [HttpPost("GetAllFeature")]
        public async Task<IActionResult> GetAllFeature([FromBody] FeatureFilterRequest featureFilterRequest)
        {
            try
            {
                var response = await _featureRepository.GetAll(featureFilterRequest, UserId);
                return Ok(new SharedResponse(true, 200, "Success", response));
            }
            catch (Exception ex)
            {
                return Ok(new SharedResponse(false, 400, ex.Message, null));
            }
        }

        [HttpPost("GetAllApproval")]
        public async Task<IActionResult> GetAllApproval([FromBody] FeatureApprovalFilterRequest? featureApprovalFilterRequest)
        {
            try
            {
                var response = await _featureApprovalRepository.GetAll(UserId, featureApprovalFilterRequest);
                return Ok(new SharedResponse(true, 200, "Success", response));
            }
            catch (Exception ex)
            {
                return Ok(new SharedResponse(false, 400, ex.Message, null));
            }
        }

        [HttpPost("GetAllPermission")]
        public async Task<IActionResult> GetAllPermission([FromBody] FeaturePermissionFilterRequest? featurePermissionFilterRequest)
        {
            try
            {
                var response = await _featurePermissionRepository.GetPermissionsByModule(Convert.ToString(featurePermissionFilterRequest.ModuleId));
                return Ok(new SharedResponse(true, 200, "Success", response));
            }
            catch (Exception ex)
            {
                return Ok(new SharedResponse(false, 400, ex.Message, null));
            }
        }

        [HttpGet("GetFeatureById")]
        public async Task<IActionResult> GetFeatureById([FromBody] int Id)
        {
            try
            {
                var response = await _featureRepository.GetFeatureById(Id);
                return Ok(new SharedResponse(true, 200, "Success", response));
            }
            catch (Exception ex)
            {
                return Ok(new SharedResponse(false, 400, ex.Message, null));
            }
        }

        [HttpGet("GetApprovalById")]
        public async Task<IActionResult> GetApprovalById([FromBody] int Id)
        {
            try
            {
                var response = await _featureApprovalRepository.GetApprovalById(Id);
                return Ok(new SharedResponse(true, 200, "Success", response));
            }
            catch (Exception ex)
            {
                return Ok(new SharedResponse(false, 400, ex.Message, null));
            }
        }

        [HttpGet("GetPermissionById")]
        public async Task<IActionResult> GetPermissionById([FromBody] int Id)
        {
            try
            {
                var response = await _featurePermissionRepository.GetPermissionById(Id);
                return Ok(new SharedResponse(true, 200, "Success", response));
            }
            catch (Exception ex)
            {
                return Ok(new SharedResponse(false, 400, ex.Message, null));
            }
        }

        [HttpPost("DeleteFeature")]
        public async Task<IActionResult> DeleteFeature([FromBody] int Id)
        {
            try
            {
                var feature = await _featureRepository.GetFeatureById(Id);

                if (feature != null)
                {
                    feature.IsDeleted = true;
                    feature.DeletedDate = DateTime.Now.ToTimeZoneTime("Arab Standard Time");
                    await _featureRepository.UpdateAsync(feature);
                    return Ok(new SharedResponse(true, 200, "Success"));
                }
                else
                {
                    return Ok(new SharedResponse(false, 404, "feature not found", null));
                }
            }
            catch (Exception ex)
            {
                return Ok(new SharedResponse(false, 400, ex.Message, null));
            }
        }

        [HttpPost("DeleteApproval")]
        public async Task<IActionResult> DeleteApproval([FromBody] int Id)
        {
            try
            {
                var approval = await _featureApprovalRepository.GetApprovalById(Id);
                if (approval != null)
                {
                    approval.IsDeleted = true;
                    approval.DeletedDate = DateTime.Now.ToTimeZoneTime("Arab Standard Time");
                    await _featureApprovalRepository.UpdateAsync(approval);
                    return Ok(new SharedResponse(true, 200, "Success"));
                }
                else
                {
                    return Ok(new SharedResponse(false, 404, "feature not found", null));
                }
            }
            catch (Exception ex)
            {
                return Ok(new SharedResponse(false, 400, ex.Message, null));
            }
        }

        [HttpPost("DeletePermission")]
        public async Task<IActionResult> DeletePermission([FromBody] int Id)
        {
            try
            {
                var permission = await _featurePermissionRepository.GetPermissionById(Id);
                if (permission != null)
                {
                    permission.IsDeleted = true;
                    permission.DeletedDate = DateTime.Now.ToTimeZoneTime("Arab Standard Time");
                    await _featurePermissionRepository.UpdateAsync(permission);
                    return Ok(new SharedResponse(true, 200, "Success"));
                }
                else
                {
                    return Ok(new SharedResponse(false, 404, "feature not found", null));
                }
            }
            catch (Exception ex)
            {
                return Ok(new SharedResponse(false, 400, ex.Message, null));
            }
        }

        [HttpGet("GetFeatureForDropdDownList")]
        public async Task<IActionResult> GetFeatureForDropdDownList()
        {
            try
            {
                var response = await _featureRepository.GetFeatureForDropdDownList(UserId);
                return Ok(new SharedResponse(true, 200, "Success", response));
            }
            catch (Exception ex)
            {
                return Ok(new SharedResponse(false, 400, ex.Message, null));
            }
        }

    }
}
