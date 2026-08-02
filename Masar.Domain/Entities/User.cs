using Masar.Domain.Entities.Idenity;
using Masar.Domain.Enums;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Masar.Domain.Entities
{
    public abstract class User : BaseEntity<int>
    {
        // Id => User_Id
        public string FullName { get; set; } = default!;
        public DateTime DateOfBirth { get; set; }
        // CreateAt => RegisterDateّ
        public Address Addresses { get; set; } = default!;
        public AccountStatus AccountStatus { get; set; }
        public string ApplicationUserId { get; set; } = default!;
        public string? PersonalPhoto { get; set; }
    }
}
