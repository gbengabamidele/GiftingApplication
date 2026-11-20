using Entities;
using Repository.Persistence.Contract;
using Service.Contract;
using Service.DTO;
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices.Marshalling;
using System.Text;

namespace Service.Concrete
{
    public class RecipientService : IRecipientService
    {
        IRecipientRepository _recipientRepository;
        IUserRepository _userRepository;
        public RecipientService(IRecipientRepository recipientRepository, IUserRepository userRepository)
        {
            _recipientRepository = recipientRepository;
            _userRepository = userRepository;
        }
        public Response AddRecipient(RecipientDTO recipient)
        {
            try
            { if (recipient == null)
                {
                    return new Response { ResponseCode = "01", ResponseMessage = "Recipient data is null" };
                }
                var user = _userRepository.GetUserByEmail(recipient.UserEmail);
                if (user == null)
                {
                    return new Response { ResponseCode = "01", ResponseMessage = "User not found" };
                }

                var RecipientEntity = new Entities.Recipient
                {
                    FirstName = recipient.FirstName,
                    LastName = recipient.LastName,
                    Address = recipient.Address,
                    NextOfKin = recipient.NextOfKin,
                    Email = recipient.Email,
                    DateOfBirth = recipient.DateOfBirth,
                    PhoneNumber = recipient.PhoneNumber,
                    Country = recipient.Country,
                    Password = recipient.Password,
                    UserId = user.Id,
                    DateCreated = DateTime.UtcNow

                };
                
                var result = _recipientRepository.CreateRecipient(RecipientEntity);
                if (!result)
                {
                    return new Response { ResponseCode = "01", ResponseMessage = "Failed to add recipient" };
                }

                return new Response { ResponseCode = "00", ResponseMessage = "Recipient added successfully" };
            }
            catch (Exception)
            {
                return new Response { ResponseCode = "01", ResponseMessage = "an error occurred when creating recipient" };

            }
        }

        public RecipientResponse GetRecipientsByUser(string userEmail)
        {
            try
            {
                if (string.IsNullOrEmpty(userEmail))
                {
                    return new RecipientResponse { ResponseCode = "01", ResponseMessage = "User email is required" };
                }

                var user = _userRepository.GetUserByEmail(userEmail);
                if (user == null)
                {
                    return new RecipientResponse { ResponseCode = "01", ResponseMessage = "User not found" };
                }
                var recipients = _recipientRepository.GetRecipientsByUserId(user.Id);
              if (recipients == null || recipients.Count == 0)
                {
                    return new RecipientResponse { ResponseCode = "02", ResponseMessage = "No recipients found for the user" };
                }
                
                
                return new RecipientResponse { ResponseCode = "00", ResponseMessage = "Recipients retrieved successfully", 
                    Recipients = recipients.ConvertAll(r => new RecipientDTO
                    {
                        FirstName = r.FirstName,
                        LastName = r.LastName,
                        Address = r.Address,
                        NextOfKin = r.NextOfKin,
                        Email = r.Email,
                        DateOfBirth = r.DateOfBirth,
                        PhoneNumber = r.PhoneNumber,
                        Country = r.Country,
                        Password = r.Password,
                        UserEmail = userEmail
                    }) };
            }
            catch (Exception)
            {
                return new RecipientResponse { ResponseCode = "01", ResponseMessage = "An error occurred while retrieving recipients" };

            }
        }        
                
    }
}
