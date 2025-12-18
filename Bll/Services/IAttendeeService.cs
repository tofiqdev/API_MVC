using Bll.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bll.Services
{
    public interface IAttendeeService
    {
        Task<IEnumerable<AttendeeDto>> GetAllAsync();
        Task<AttendeeDto> GetByIdAsync(int id);
        Task<IEnumerable<AttendeeDto>> GetByEventIdAsync(int eventId);
        Task<AttendeeDto> CreateAsync(CreateAttendeeDto dto);
        Task<AttendeeDto> UpdateAsync(int id, CreateAttendeeDto dto);
        Task<bool> DeleteAsync(int id);
        Task<int> GetAttendeeCountByEventAsync(int eventId);
    }
}
