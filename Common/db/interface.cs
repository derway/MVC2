using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Common.Db.Dto;

namespace Common.Db
{
    public interface IUserDao
    {
        Task<UserDto?> GetUserByIdAsync(int userId);
        Task<List<UserDto>> GetTopUsersAsync(int count);
    }

    public interface IDepartmentDao
    {
        Task<List<DepartmentDto>> GetAllDepartmentsAsync();
    }

    public interface IGroupDao
    {
        Task<List<GroupDto>> GetGroupsByUserAsync(int userSeqId);
    }
}
