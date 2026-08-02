using Masar.Shared.SOSAlertModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Masar.Services_Abstraction
{
    public interface ISOSService
    {
        Task<int> TriggerSOSAsync(CreateSOSRequestDTO requestDto);

        Task ResolveSOSAsync(ResolveSOSDTO resolveDto);
        // Display SOS Alert for Caregiver
        Task<IReadOnlyList<ActiveSOSAlertDTO>> GetCaregiverActiveAlertsAsync(int caregiverId); 

        // Dashboard Admin
        Task<IReadOnlyList<ActiveSOSAlertDTO>> GetActiveAlertsAsync();

        public Task AcknowledgeSOSAsync(int SOSAlertId);
    }
}
