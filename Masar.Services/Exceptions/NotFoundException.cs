using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Masar.Services.Exceptions
{
    public abstract class NotFoundException(string message) : Exception(message);
    public sealed class DriverNotFound:NotFoundException
    {
        public DriverNotFound(int id):base($"Driver with id {id} not found") { }
        public DriverNotFound():base($"Drivers not found") { }
    }
    public class UserNotFound: NotFoundException
    {
        public UserNotFound(int id):base($"User with id {id} not found"){ }
        public UserNotFound(string id):base($"User with id {id} not found"){ }
        public UserNotFound():base($"Users not found") { }
    }
    class ReportNotFound: NotFoundException
    {
        public ReportNotFound(int id):base($"Report with id {id} not found") { }
        public ReportNotFound():base($"Reports not found") { }
    }
    class InviteNotFound : NotFoundException
    {
        public InviteNotFound(int id):base($"Invite with id {id} not found") { }
        public InviteNotFound():base($"Invites not found") { }
    }
    class TripNotFound : NotFoundException
    {
        public TripNotFound(int id) : base($"Trip with id {id} not found") { }
        public TripNotFound() : base($"Trips not found") { }
    }

}
