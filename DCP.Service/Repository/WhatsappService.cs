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
using Websocket.Client.Logging;

namespace DCP.Service.Repository
{
    public class WhatsappService : IWhatsappService
    {
        public async Task<AddUpdateDelete> SendDispatchNotification(List<DispatchDTO> model)
        {
            // Find your Account SID and Auth Token at twilio.com/console
            // and set the environment variables. See http://twil.io/secure
            string accountSid = "AC23e850960bf50d6e540da3cf5ada4013";
            string authToken = "cde2f5a4af9cf2139c4e3a6bbbedf3f4";
            try
            {
                TwilioClient.Init(accountSid, authToken);

                string bodyMessage = "";

                foreach (DispatchDTO x in model)
                {
                    if (!string.IsNullOrEmpty(x.OperatorContactNo))
                    {
                        bodyMessage = DispatchTemplates.OperatorTemplateString;

                        bodyMessage = bodyMessage.Replace("<number_of_parttime>", x.Number_Of_Parttime);
                        bodyMessage = bodyMessage.Replace("<pump_machine_number>", x.Pump_Machine_Number);
                        bodyMessage = bodyMessage.Replace("<site_name>", x.Site_Name);
                        bodyMessage = bodyMessage.Replace("<staff_name>", x.Staff_Name);
                        bodyMessage = bodyMessage.Replace("<site_location>", x.Site_Location);
                        bodyMessage = bodyMessage.Replace("<ticket_start_time>", x.Ticket_Start_Time);
                        bodyMessage = bodyMessage.Replace("<ticket_work_date>", x.Ticket_Work_Date);
                        bodyMessage = bodyMessage.Replace("<site_contact_person_phone>", x.Site_Contact_Person_Phone);
                        bodyMessage = bodyMessage.Replace("<customer_company>", x.Customer_Company);
                        bodyMessage = bodyMessage.Replace("<parttime_list>", x.Parttime_List);

                        try
                        {
                            var message = MessageResource.Create(
                                body: bodyMessage,
                                from: new Twilio.Types.PhoneNumber("whatsapp:+14155238886"),
                                to: new Twilio.Types.PhoneNumber("whatsapp:+917398565099")
                            );
                        }
                        catch (Exception ex)
                        {

                        }
                        

                        if (!string.IsNullOrEmpty(x.PipeFixerContactNo))
                        {
                            if (x.PipeFixerContactNo.Contains(','))
                            {
                                var Names = x.Parttime_List.Split(',').ToList();
                                var Contacts = x.PipeFixerContactNo.Split(',').ToList();
                                for (int i = 0; i < Contacts.Count; i++)
                                {
                                    bodyMessage = DispatchTemplates.PipeFixerTemplate2;

                                    bodyMessage = bodyMessage.Replace("<number_of_parttime>", x.Number_Of_Parttime);
                                    bodyMessage = bodyMessage.Replace("<pump_machine_number>", x.Pump_Machine_Number);
                                    bodyMessage = bodyMessage.Replace("<site_name>", x.Site_Name);
                                    bodyMessage = bodyMessage.Replace("<staff_name>", x.Staff_Name);
                                    bodyMessage = bodyMessage.Replace("<site_location>", x.Site_Location);
                                    bodyMessage = bodyMessage.Replace("<ticket_start_time>", x.Ticket_Start_Time);
                                    bodyMessage = bodyMessage.Replace("<ticket_work_date>", x.Ticket_Work_Date);
                                    bodyMessage = bodyMessage.Replace("<site_contact_person_phone>", x.Site_Contact_Person_Phone);
                                    bodyMessage = bodyMessage.Replace("<customer_company>", x.Customer_Company);
                                    bodyMessage = bodyMessage.Replace("<parttime_list>", x.Parttime_List);
                                    try
                                    {
                                        var message = MessageResource.Create(
                                            body: bodyMessage,
                                            from: new Twilio.Types.PhoneNumber("whatsapp:+14155238886"),
                                            to: new Twilio.Types.PhoneNumber("whatsapp:+91" + Contacts[i])
                                        );
                                    }
                                    catch (Exception ex)
                                    {

                                    }
                                    
                                }
                            }
                            else
                            {
                                bodyMessage = DispatchTemplates.PipeFixerTemplate2;

                                bodyMessage = bodyMessage.Replace("<number_of_parttime>", x.Number_Of_Parttime);
                                bodyMessage = bodyMessage.Replace("<pump_machine_number>", x.Pump_Machine_Number);
                                bodyMessage = bodyMessage.Replace("<site_name>", x.Site_Name);
                                bodyMessage = bodyMessage.Replace("<staff_name>", x.Staff_Name);
                                bodyMessage = bodyMessage.Replace("<site_location>", x.Site_Location);
                                bodyMessage = bodyMessage.Replace("<ticket_start_time>", x.Ticket_Start_Time);
                                bodyMessage = bodyMessage.Replace("<ticket_work_date>", x.Ticket_Work_Date);
                                bodyMessage = bodyMessage.Replace("<site_contact_person_phone>", x.Site_Contact_Person_Phone);
                                bodyMessage = bodyMessage.Replace("<customer_company>", x.Customer_Company);
                                bodyMessage = bodyMessage.Replace("<parttime_list>", x.Parttime_List);
                                
                                try
                                {
                                    var message = MessageResource.Create(
                                       body: bodyMessage,
                                       from: new Twilio.Types.PhoneNumber("whatsapp:+14155238886"),
                                       to: new Twilio.Types.PhoneNumber("whatsapp:+91" + x.PipeFixerContactNo)
                                    );

                                }
                                catch (Exception ex)
                                {

                                }
                                
                            }
                        }


                    }
                    else
                    {
                        // send message to all the pipe fixers only
                        if (!string.IsNullOrEmpty(x.PipeFixerContactNo))
                        {
                            if (x.PipeFixerContactNo.Contains(','))
                            {
                                var Names = x.Parttime_List.Split(',').ToList();
                                var Contacts = x.PipeFixerContactNo.Split(',').ToList();
                                for (int i = 0; i < Contacts.Count; i++)
                                {
                                    bodyMessage = DispatchTemplates.PipeFixerTemplate1;

                                    bodyMessage = bodyMessage.Replace("<number_of_parttime>", x.Number_Of_Parttime);
                                    bodyMessage = bodyMessage.Replace("<pump_machine_number>", x.Pump_Machine_Number);
                                    bodyMessage = bodyMessage.Replace("<site_name>", x.Site_Name);
                                    bodyMessage = bodyMessage.Replace("<staff_name>", x.Staff_Name);
                                    bodyMessage = bodyMessage.Replace("<site_location>", x.Site_Location);
                                    bodyMessage = bodyMessage.Replace("<ticket_start_time>", x.Ticket_Start_Time);
                                    bodyMessage = bodyMessage.Replace("<ticket_work_date>", x.Ticket_Work_Date);
                                    bodyMessage = bodyMessage.Replace("<site_contact_person_phone>", x.Site_Contact_Person_Phone);
                                    bodyMessage = bodyMessage.Replace("<customer_company>", x.Customer_Company);
                                    bodyMessage = bodyMessage.Replace("<parttime_list>", x.Parttime_List);
                                    try
                                    {
                                        var message = MessageResource.Create(
                                            body: bodyMessage,
                                            from: new Twilio.Types.PhoneNumber("whatsapp:+14155238886"),
                                            to: new Twilio.Types.PhoneNumber("whatsapp:+91" + Contacts[i])
                                        );
                                    }
                                    catch (Exception ex)
                                    {

                                    }
                                    
                                }
                            }
                            else
                            {
                                bodyMessage = DispatchTemplates.PipeFixerTemplate1;

                                bodyMessage = bodyMessage.Replace("<number_of_parttime>", x.Number_Of_Parttime);
                                bodyMessage = bodyMessage.Replace("<pump_machine_number>", x.Pump_Machine_Number);
                                bodyMessage = bodyMessage.Replace("<site_name>", x.Site_Name);
                                bodyMessage = bodyMessage.Replace("<staff_name>", x.Staff_Name);
                                bodyMessage = bodyMessage.Replace("<site_location>", x.Site_Location);
                                bodyMessage = bodyMessage.Replace("<ticket_start_time>", x.Ticket_Start_Time);
                                bodyMessage = bodyMessage.Replace("<ticket_work_date>", x.Ticket_Work_Date);
                                bodyMessage = bodyMessage.Replace("<site_contact_person_phone>", x.Site_Contact_Person_Phone);
                                bodyMessage = bodyMessage.Replace("<customer_company>", x.Customer_Company);
                                bodyMessage = bodyMessage.Replace("<parttime_list>", x.Parttime_List);

                                try
                                {
                                    var message = MessageResource.Create(
                                        body: bodyMessage,
                                        from: new Twilio.Types.PhoneNumber("whatsapp:+14155238886"),
                                        to: new Twilio.Types.PhoneNumber("whatsapp:+91" + x.PipeFixerContactNo)
                                    );
                                }
                                catch (Exception ex)
                                {

                                }
                                
                            }
                        }
                    }
                }

            }
            catch (Exception ex)
            {

            }

            return new AddUpdateDelete() { Status = true };
        }

        public async Task<AddUpdateDelete> SendEndorsePDF(string pdfUrl, string SiteContactNo, string ticketNo)
        {
            // Find your Account SID and Auth Token at twilio.com/console
            // and set the environment variables. See http://twil.io/secure
            string accountSid = "AC23e850960bf50d6e540da3cf5ada4013";
            string authToken = "cde2f5a4af9cf2139c4e3a6bbbedf3f4";

            MessageResource message;

            try
            {
                TwilioClient.Init(accountSid, authToken);

                string bodyMessage = "";

                bodyMessage = DispatchTemplates.ClientEndorseTemplateString;

                bodyMessage = bodyMessage.Replace("<ticket_no>", ticketNo);

                try
                {
                    message = MessageResource.Create(
                        body: bodyMessage,
                        mediaUrl: new List<Uri> { new Uri(pdfUrl) },
                        from: new Twilio.Types.PhoneNumber("whatsapp:+14155238886"),
                        to: new Twilio.Types.PhoneNumber($"whatsapp:{SiteContactNo}")
                    );

                    return new AddUpdateDelete() { Status = true, Data = message };
                }
                catch (Exception ex)
                {
                    return new AddUpdateDelete() { Status = false, Data = ex };
                }
            }
            catch (Exception ex)
            {
                return new AddUpdateDelete() { Status = false, Data = ex };
            }

            
        }

    }
}
