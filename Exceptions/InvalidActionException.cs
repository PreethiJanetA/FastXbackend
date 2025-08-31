//using AutoMapper;
//using FastxWebApi.Context;
//using FastxWebApi.Exceptions;
//using FastxWebApi.Interfaces;
//using FastxWebApi.Models;
//using FastxWebApi.Models.DTOs;
//using FastxWebApi.Repository;
//using Microsoft.EntityFrameworkCore;
//using Microsoft.EntityFrameworkCore.Storage;

namespace FastxWebApi.Exceptions
{
    [Serializable]
    internal class InvalidActionException : Exception
    {
        public InvalidActionException()
        {
        }

        public InvalidActionException(string? message) : base(message)
        {
        }

        public InvalidActionException(string? message, Exception? innerException) : base(message, innerException)
        {
        }
    }
}