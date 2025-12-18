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
    public class EventService : IEventService
    {
        private readonly AppDbContext _context;

        public EventService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<EventDto>> GetAllAsync()
        {
            return await _context.Events
                .Select(e => new EventDto
                {
                    Id = e.Id,
                    Name = e.Name,
                    Description = e.Description,
                    EventDate = e.EventDate,
                    Location = e.Location,
                    Capacity = e.Capacity
                }).ToListAsync();
        }

        public async Task<EventDto> GetByIdAsync(int id)
        {
            var evt = await _context.Events.FindAsync(id);
            if (evt == null) return null;

            return new EventDto
            {
                Id = evt.Id,
                Name = evt.Name,
                Description = evt.Description,
                EventDate = evt.EventDate,
                Location = evt.Location,
                Capacity = evt.Capacity
            };
        }

        public async Task<EventDto> CreateAsync(CreateEventDto dto)
        {
            var evt = new Event
            {
                Name = dto.Name,
                Description = dto.Description,
                EventDate = dto.EventDate,
                Location = dto.Location,
                Capacity = dto.Capacity,
                CreatedAt = DateTime.UtcNow
            };

            _context.Events.Add(evt);
            await _context.SaveChangesAsync();

            return new EventDto
            {
                Id = evt.Id,
                Name = evt.Name,
                Description = evt.Description,
                EventDate = evt.EventDate,
                Location = evt.Location,
                Capacity = evt.Capacity
            };
        }

        public async Task<EventDto> UpdateAsync(int id, CreateEventDto dto)
        {
            var evt = await _context.Events.FindAsync(id);
            if (evt == null) return null;

            evt.Name = dto.Name;
            evt.Description = dto.Description;
            evt.EventDate = dto.EventDate;
            evt.Location = dto.Location;
            evt.Capacity = dto.Capacity;

            await _context.SaveChangesAsync();

            return new EventDto
            {
                Id = evt.Id,
                Name = evt.Name,
                Description = evt.Description,
                EventDate = evt.EventDate,
                Location = evt.Location,
                Capacity = evt.Capacity
            };
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var evt = await _context.Events.FindAsync(id);
            if (evt == null) return false;

            _context.Events.Remove(evt);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
