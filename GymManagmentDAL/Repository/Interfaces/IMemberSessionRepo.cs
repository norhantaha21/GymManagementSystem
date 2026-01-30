using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagmentDAL.Repository.Interfaces
{
    public interface IMemberSessionRepo : IGenericRepo<MemberSession>
    {
        IEnumerable<MemberSession> GetSessionById(int sessionId);
    }
}
