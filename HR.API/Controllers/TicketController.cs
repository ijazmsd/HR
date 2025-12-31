using AutoMapper;
using HR.API.Controllers.Base;
using HR.Core.Entities;
using HR.Core.Interface.Repositories;
using HR.Shared.Enum;
using HR.Shared.Extentions;
using HR.Shared.Request.Ticket;
using HR.Shared.Request.TicketComment;
using HR.Shared.Response.Shared;
using Microsoft.AspNetCore.Mvc;

namespace HR.API.Controllers
{
    public class TicketController : ApiBaseController
    {
        private readonly ITicketRepository _ticketRepository;
        private readonly IMapper _mapper;
        private readonly ITicketCommentRepository _commentRepository;
        private readonly ITicketAttachmentRepository _attachmentRepository;
        private readonly ITicketCommentAttachmentRepository _attachmentAttachmentRepository;
        private readonly ITicketFollowerRepository _followerRepository;

        public TicketController(
            ITicketRepository ticketRepository,
            IMapper mapper,
            ITicketCommentRepository commentRepository,
            ITicketAttachmentRepository attachmentRepository,
            ITicketCommentAttachmentRepository commentAttachmentRepository,
            ITicketFollowerRepository ticketFollowerRepository
            )
        {
            _ticketRepository = ticketRepository;
            _mapper = mapper;
            _commentRepository = commentRepository;
            _attachmentRepository = attachmentRepository;
            _attachmentAttachmentRepository = commentAttachmentRepository;
            _followerRepository = ticketFollowerRepository;
        }

        [HttpPost("Save")]
        public async Task<IActionResult> Save([FromBody] TicketRequest ticketRequest)
        {
            try
            {
                Ticket ticket;
                ticket = _mapper.Map<Ticket>(ticketRequest);
                if (ticketRequest.ID > 0)
                {
                    ticket = await _ticketRepository.GetByIdAsync(ticketRequest.ID);
                    ticket.TicketStatus = ticketRequest.TicketStatus;
                    ticket.AssigneeID = ticketRequest.AssigneeID;
                    ticket.Title = ticketRequest.Title;
                    ticket.Description = ticketRequest.Description;
                    ticket.Title = ticketRequest.Title;
                    ticket.Priority = ticketRequest.Priority;
                    ticket.ModifiedBy = UserId;
                    ticket.ModifiedDate = DateTime.Now.ToTimeZoneTime("Arab Standard Time");
                    await _ticketRepository.UpdateAsync(ticket);
                    if (ticketRequest.SelectedFollowerID?.Count > 0)
                    {
                        foreach (var followerId in ticketRequest.SelectedFollowerID)
                        {
                            var existingfollowerer = await _followerRepository.GetExistingFollower(followerId, ticket.ID);
                            if (existingfollowerer != null)
                            {
                                existingfollowerer.ModifiedBy = UserId;
                                existingfollowerer.ModifiedDate = DateTime.Now.ToTimeZoneTime("Arab Standard Time");
                                existingfollowerer.FollowerID = followerId;

                                await _followerRepository.UpdateAsync(existingfollowerer);
                            }
                            else
                            {
                                var ticketFollower = new TicketFollower
                                {
                                    TicketID = ticket.ID,
                                    FollowerID = followerId,
                                    CreatedBy = UserId,
                                    CreatedDate = DateTime.Now.ToTimeZoneTime("Arab Standard Time"),
                                    IsDeleted = false
                                };
                                await _followerRepository.AddAsync(ticketFollower);
                            }

                        }

                    }
                    //Handle  attachments
                    if (ticketRequest.Attachment?.Count > 0 && ticketRequest.Attachment != null)
                    {
                        foreach (var item in ticketRequest.Attachment)
                        {
                            var attachment = new TicketAttachment
                            {
                                TicketID = ticket.ID,
                                Attachment = item,
                                IsDeleted = false
                            };

                            attachment.CreatedDate = DateTime.Now.ToTimeZoneTime("Arab Standard Time");
                            attachment.CreatedBy = UserId;
                            attachment.IsDeleted = false;
                            await _attachmentRepository.AddAsync(attachment);
                        }

                    }

                }
                else
                {
                    ticket.CreatedBy = UserId;
                    ticket.TicketStatus = (int)TicketStatus.New;
                    ticket.CreatedDate = DateTime.Now.ToTimeZoneTime("Arab Standard Time");
                    ticket.IsDeleted = false;
                    await _ticketRepository.AddAsync(ticket);

                    if (ticketRequest.SelectedFollowerID?.Count > 0)
                    {
                        foreach (var followerId in ticketRequest.SelectedFollowerID)
                        {
                            var ticketFollower = new TicketFollower
                            {
                                TicketID = ticket.ID,
                                FollowerID = followerId,
                                CreatedBy = UserId,
                                CreatedDate = DateTime.Now.ToTimeZoneTime("Arab Standard Time"),
                                IsDeleted = false

                            };

                            await _followerRepository.AddAsync(ticketFollower);
                        }

                    }

                    if (ticketRequest.Attachment?.Count > 0 && ticketRequest.Attachment != null)
                    {
                        foreach (var item in ticketRequest.Attachment)
                        {
                            var attachment = new TicketAttachment
                            {
                                TicketID = ticket.ID,
                                Attachment = item,
                                IsDeleted = false
                            };

                            attachment.CreatedDate = DateTime.Now.ToTimeZoneTime("Arab Standard Time");
                            attachment.CreatedBy = UserId;
                            await _attachmentRepository.AddAsync(attachment);
                        }

                    }
                }

                return Ok(new SharedResponse(true, 200, "Success"));
            }
            catch (Exception ex)
            {
                return Ok(new SharedResponse(false, 400, ex.Message, null));
            }
        }

        [HttpPost("GetAll")]
        public async Task<IActionResult> GetAll([FromForm] TicketFilterRequest? ticketFilterRequest)
        {
            try
            {
                var response = await _ticketRepository.GetAll(UserId, ticketFilterRequest);
                return Ok(new SharedResponse(true, 200, "Success", response));
            }
            catch (Exception ex)
            {
                return Ok(new SharedResponse(false, 400, ex.Message, null));
            }
        }

        [HttpPost("GetByID")]
        public async Task<IActionResult> GetByID([FromBody] int Id)
        {
            try
            {
                var response = await _ticketRepository.GetById(Id);
                return Ok(new SharedResponse(true, 200, "Success", response));
            }
            catch (Exception ex)
            {
                return Ok(new SharedResponse(false, 400, ex.Message, null));
            }
        }

        [HttpPost("SaveComment")]
        public async Task<IActionResult> SaveComment([FromBody] TicketCommentRequest ticketCommentRequest)
        {
            try
            {
                TicketComment ticketComment;

                if (ticketCommentRequest.ID > 0)
                {
                    // Fetch existing comment
                    ticketComment = await _commentRepository.GetByIdAsync(ticketCommentRequest.ID);
                    if (ticketComment == null)
                    {
                        return Ok(new SharedResponse(false, 404, "Comment not found."));
                    }

                    // Update comment fields
                    ticketComment.Comments = ticketCommentRequest.Comments;
                    ticketComment.TicketID = ticketCommentRequest.TicketID;
                    ticketComment.ModifiedBy = UserId;
                    ticketComment.ModifiedDate = DateTime.Now.ToTimeZoneTime("Arab Standard Time");

                    await _commentRepository.UpdateAsync(ticketComment);
                }
                else
                {
                    ticketComment = _mapper.Map<TicketComment>(ticketCommentRequest);

                    ticketComment.CreatedBy = UserId;
                    ticketComment.CreatedDate = DateTime.Now.ToTimeZoneTime("Arab Standard Time");
                    ticketComment.IsDeleted = false;

                    await _commentRepository.AddAsync(ticketComment);

                    // Update ticket status
                    var ticket = await _ticketRepository.GetByIdAsync(ticketCommentRequest.TicketID);
                    if (ticket == null)
                    {
                        return Ok(new SharedResponse(false, 404, "Ticket not found."));
                    }

                    ticket.TicketStatus = (int)TicketStatus.InProgress;
                    ticket.ModifiedBy = UserId;
                    ticket.ModifiedDate = DateTime.Now.ToTimeZoneTime("Arab Standard Time");

                    await _ticketRepository.UpdateAsync(ticket);
                }

                // Handle attachments
                if (ticketCommentRequest.Attachment?.Count > 0)
                {
                    foreach (var attachment in ticketCommentRequest.Attachment)
                    {
                        var ticketCommentAttachment = new TicketCommentAttachment
                        {
                            TicketCommentID = ticketComment.ID,
                            Attachment = attachment,
                            CreatedBy = UserId,
                            CreatedDate = DateTime.Now.ToTimeZoneTime("Arab Standard Time"),
                            IsDeleted = false
                        };

                        await _attachmentAttachmentRepository.AddAsync(ticketCommentAttachment);
                    }
                }

                return Ok(new SharedResponse(true, 200, "Success"));
            }
            catch (Exception ex)
            {

                return Ok(new SharedResponse(false, 400, ex.Message, null));
            }
        }

        [HttpPost("GetComment")]
        public async Task<IActionResult> GetAllComment([FromBody] long ticketId)
        {
            try
            {
                var response = await _commentRepository.GetAllComment(ticketId);
                return Ok(new SharedResponse(true, 200, "Success", response));
            }
            catch (Exception ex)
            {
                return Ok(new SharedResponse(false, 400, ex.Message, null));
            }
        }

        [HttpPost("Close")]
        public async Task<IActionResult> Close([FromBody] long ticketId)
        {
            try
            {
                var ticket = await _ticketRepository.GetByIdAsync(ticketId);
                if (ticket != null)
                {
                    ticket.TicketStatus = (int)TicketStatus.Close;
                    ticket.ModifiedBy = UserId;
                    ticket.ModifiedDate = DateTime.Now.ToTimeZoneTime("Arab Standard Time");
                    await _ticketRepository.UpdateAsync(ticket);
                }
                else
                {
                    return Ok(new SharedResponse(false, 200, "Ticket Not Found"));
                }
                return Ok(new SharedResponse(true, 200, "Success"));
            }
            catch (Exception ex)
            {
                return Ok(new SharedResponse(false, 400, ex.Message, null));
            }
        }

        [HttpPost("Complete")]
        public async Task<IActionResult> Complete([FromBody] long ticketId)
        {
            try
            {
                var ticket = await _ticketRepository.GetByIdAsync(ticketId);
                if (ticket != null)
                {
                    ticket.TicketStatus = (int)TicketStatus.Complete;
                    ticket.ModifiedBy = UserId;
                    ticket.ModifiedDate = DateTime.Now.ToTimeZoneTime("Arab Standard Time");
                    await _ticketRepository.UpdateAsync(ticket);
                }
                else
                {
                    return Ok(new SharedResponse(false, 200, "Ticket Not Found"));
                }
                return Ok(new SharedResponse(true, 200, "Success"));
            }
            catch (Exception ex)
            {
                return Ok(new SharedResponse(false, 400, ex.Message, null));
            }
        }
    }
}
