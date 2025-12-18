using Bll.DTOs;
using DataAccessLayer.Data;
using Entity.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bll.Services
{
    public class AttendeeService : IAttendeeService
    {
        private readonly AppDbContext _context;

        public AttendeeService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<AttendeeDto>> GetAllAsync()
        {
            return await _context.Attendees
                .Select(a => new AttendeeDto
                {
                    Id = a.Id,
                    FirstName = a.FirstName,
                    LastName = a.LastName,
                    Email = a.Email,
                    Phone = a.Phone,
                    EventId = a.EventId
                }).ToListAsync();
        }

        public async Task<AttendeeDto> GetByIdAsync(int id)
        {
            var attendee = await _context.Attendees.FindAsync(id);
            if (attendee == null) return null;

            return new AttendeeDto
            {
                Id = attendee.Id,
                FirstName = attendee.FirstName,
                LastName = attendee.LastName,
                Email = attendee.Email,
                Phone = attendee.Phone,
                EventId = attendee.EventId
            };
        }

        public async Task<IEnumerable<AttendeeDto>> GetByEventIdAsync(int eventId)
        {
            return await _context.Attendees
                .Where(a => a.EventId == eventId)
                .Select(a => new AttendeeDto
                {
                    Id = a.Id,
                    FirstName = a.FirstName,
                    LastName = a.LastName,
                    Email = a.Email,
                    Phone = a.Phone,
                    EventId = a.EventId
                }).ToListAsync();
        }

        public async Task<AttendeeDto> CreateAsync(CreateAttendeeDto dto)
        {
            // Check if event exists
            var eventExists = await _context.Events.AnyAsync(e => e.Id == dto.EventId);
            if (!eventExists)
                throw new Exception("Event not found");

            // Check event capacity
            var currentCount = await _context.Attendees.CountAsync(a => a.EventId == dto.EventId);
            var eventCapacity = await _context.Events
                .Where(e => e.Id == dto.EventId)
                .Select(e => e.Capacity)
                .FirstOrDefaultAsync();

            if (currentCount >= eventCapacity)
                throw new Exception("Event is full");

            // Check if email already registered for this event
            var emailExists = await _context.Attendees
                .AnyAsync(a => a.Email == dto.Email && a.EventId == dto.EventId);
            if (emailExists)
                throw new Exception("This email is already registered for this event");

            var attendee = new Attendee
            {
                FirstName = dto.FirstName,
                LastName = dto.LastName,
                Email = dto.Email,
                Phone = dto.Phone,
                EventId = dto.EventId,
                RegisteredAt = DateTime.UtcNow
            };

            _context.Attendees.Add(attendee);
            await _context.SaveChangesAsync();

            return new AttendeeDto
            {
                Id = attendee.Id,
                FirstName = attendee.FirstName,
                LastName = attendee.LastName,
                Email = attendee.Email,
                Phone = attendee.Phone,
                EventId = attendee.EventId
            };
        }

        public async Task<AttendeeDto> UpdateAsync(int id, CreateAttendeeDto dto)
        {
            var attendee = await _context.Attendees.FindAsync(id);
            if (attendee == null) return null;

            // Check if event exists
            var eventExists = await _context.Events.AnyAsync(e => e.Id == dto.EventId);
            if (!eventExists)
                throw new Exception("Event not found");

            // Check if email already registered for this event (excluding current attendee)
            var emailExists = await _context.Attendees
                .AnyAsync(a => a.Email == dto.Email && a.EventId == dto.EventId && a.Id != id);
            if (emailExists)
                throw new Exception("This email is already registered for this event");

            attendee.FirstName = dto.FirstName;
            attendee.LastName = dto.LastName;
            attendee.Email = dto.Email;
            attendee.Phone = dto.Phone;
            attendee.EventId = dto.EventId;

            await _context.SaveChangesAsync();

            return new AttendeeDto
            {
                Id = attendee.Id,
                FirstName = attendee.FirstName,
                LastName = attendee.LastName,
                Email = attendee.Email,
                Phone = attendee.Phone,
                EventId = attendee.EventId
            };
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var attendee = await _context.Attendees.FindAsync(id);
            if (attendee == null) return false;

            _context.Attendees.Remove(attendee);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<int> GetAttendeeCountByEventAsync(int eventId)
        {
            return await _context.Attendees.CountAsync(a => a.EventId == eventId);
        }
    }
}
