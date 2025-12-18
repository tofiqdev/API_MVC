using Bll.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bll.Services
{
    public interface IEventService
    {
        Task<IEnumerable<EventDto>> GetAllAsync();
        Task<EventDto> GetByIdAsync(int id);
        Task<EventDto> CreateAsync(CreateEventDto dto);
        Task<EventDto> UpdateAsync(int id, CreateEventDto dto);
        Task<bool> DeleteAsync(int id);
    }
}
