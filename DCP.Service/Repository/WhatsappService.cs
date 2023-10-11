using Dapper;
using FormGeneratorDTOs.DTOs;
using DCP.DTO.Common;
using DCP.Service.IRepository;
using DCP.Utility.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Mvc;
using DCP.DTO.Contract;
using System.Reflection;
using Microsoft.IdentityModel.Tokens;
using Newtonsoft.Json;
using DCP.DTO.Calendar;
using static Microsoft.IO.RecyclableMemoryStreamManager;
using DCP.DTO.Invoice;
using Twilio;
using Twilio.Rest.Api.V2010.Account;
using DCP.DTO.Whatsapp;

namespace DCP.Service.Repository
{
    public class WhatsappService : IWhatsappService
    {
        public async Task<AddUpdateDelete> SendDispatchNotification(bool OperatorDispatch = false, bool PipeFixerDispatch = false, DispatchDTO model)
        {
            // Find your Account SID and Auth Token at twilio.com/console
            // and set the environment variables. See http://twil.io/secure
            string accountSid = Environment.GetEnvironmentVariable("TWILIO_ACCOUNT_SID");
            string authToken = Environment.GetEnvironmentVariable("TWILIO_AUTH_TOKEN");

            TwilioClient.Init(accountSid, authToken);

            string bodyMessage = "";

            if (OperatorDispatch && PipeFixerDispatch)
            {
                bodyMessage = DTO.Whatsapp.DispatchTemplates.PipeFixerTemplate2;
            }else if (OperatorDispatch && !PipeFixerDispatch)
            {
                bodyMessage = DTO.Whatsapp.DispatchTemplates.OperatorTemplateString;
            }else if(!OperatorDispatch && PipeFixerDispatch)
            {
                bodyMessage = DTO.Whatsapp.DispatchTemplates.PipeFixerTemplate1;
            }

            // map data to bodyMessage


            var message = MessageResource.Create(
                body: bodyMessage,
                from: new Twilio.Types.PhoneNumber("whatsapp:+14155238886"),
                to: new Twilio.Types.PhoneNumber("whatsapp:+15005550006")
            );

            Console.WriteLine(message.Sid);

            return new AddUpdateDelete() { Status = true };
        }

    }
}
