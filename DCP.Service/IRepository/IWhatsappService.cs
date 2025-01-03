using FormGeneratorDTOs.DTOs;
using DCP.DTO.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DCP.DTO.Contract;
using DCP.DTO.Calendar;
using DCP.DTO.Invoice;
using DCP.DTO.Whatsapp;

namespace DCP.Service.IRepository
{
    public interface IWhatsappService
    {
        Task<AddUpdateDelete> SendDispatchNotification(List<DispatchDTO> model);

        Task<AddUpdateDelete> SendEndorsePDF(string pdfPath, string SiteContactNo, string ticketNo);
    }
}
