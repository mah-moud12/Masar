using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Masar.Services.Exceptions
{
    public class InvalidOperationExceptionn(string message) : Exception(message);
    class InvalidOperation(string message) : InvalidOperationExceptionn(message);
}