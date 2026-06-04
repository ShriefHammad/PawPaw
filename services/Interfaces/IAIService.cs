using Core.Dtos.AI;
using Core.Result;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Interfaces
{
    public interface IAIService
    {
        // For text-only advice
        Task<Service_Result<PetAdviceResponseDto>> GetTextAdviceAsync(string message);
        // For image analysis (and optional accompanying text)
        Task<Service_Result<PetAdviceResponseDto>> GetImageAdviceAsync(string? text, IFormFile? photo);
    }
}
